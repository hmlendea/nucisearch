using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;
using NUnit.Framework;
using NuciSearch.Services;

namespace NuciSearch.UnitTests.Services
{
    [TestFixture]
    public sealed class GeolocationServiceTests
    {
        private RecordingLogger logger = null!;
        private MemoryCache cache = null!;

        [SetUp]
        public void SetUp()
        {
            logger = new RecordingLogger();
            cache = new MemoryCache(new MemoryCacheOptions());
        }

        [TearDown]
        public void TearDown() => cache.Dispose();

        // ── Private, loopback and unparseable addresses ───────────────────────

        [TestCase("127.0.0.1")]
        [TestCase("127.0.0.0")]
        [TestCase("127.255.255.255")]
        [TestCase("127.5.6.7")]
        [TestCase("::1")]
        [TestCase("192.168.0.1")]
        [TestCase("192.168.255.255")]
        [TestCase("10.0.0.1")]
        [TestCase("10.255.255.255")]
        [TestCase("172.16.0.1")]
        [TestCase("172.31.255.255")]
        [TestCase("172.20.0.5")]
        [TestCase("")]
        [TestCase(" ")]
        [TestCase("not-an-ip")]
        [TestCase("999.999.999.999")]
        [TestCase("example.com")]
        [TestCase("256.0.0.1")]
        [TestCase("1.2.3.4.5")]
        [TestCase(" 8.8.8.8 ")]
        [TestCase("8.8.8.8 ")]
        [TestCase("-1.0.0.0")]
        public async Task GivenAPrivateLoopbackOrUnparseableIp_WhenResolving_ThenRomaniaWithNoHttpCall(
            string ipAddress)
        {
            (GeolocationService service, StubHttpClientFactory factory) = BuildService(
                _ => StubResponses.Json("{\"country_code\":\"US\"}"));

            string result = await service.GetCountryCodeAsync(ipAddress);

            Assert.That(result, Is.EqualTo("RO"));
            Assert.That(factory.RequestUris, Is.Empty);
            Assert.That(logger.Entries, Is.Empty);
        }

        // ── Public addresses resolve through ipwho.is ─────────────────────────

        [TestCase("8.8.8.8")]
        [TestCase("1.1.1.1")]
        [TestCase("172.15.0.1")]
        [TestCase("172.32.0.1")]
        [TestCase("11.0.0.1")]
        [TestCase("192.167.0.1")]
        [TestCase("192.169.0.1")]
        [TestCase("203.0.113.7")]
        [TestCase("198.51.100.9")]
        [TestCase("192.0.2.44")]
        [TestCase("2001:db8::1")]
        [TestCase("0.0.0.0")]
        [TestCase("fe80::1")]
        [TestCase("::")]
        [TestCase("::ffff:192.168.0.1")]
        [TestCase("2606:4700:4700::1111")]
        public async Task GivenAPublicIp_WhenResolving_ThenCountryCodeFromIpWhoIsIsReturned(
            string ipAddress)
        {
            (GeolocationService service, StubHttpClientFactory factory) = BuildService(
                _ => StubResponses.Json("{\"country_code\":\"US\"}"));

            string result = await service.GetCountryCodeAsync(ipAddress);

            Assert.That(result, Is.EqualTo("US"));
            Assert.That(factory.RequestUris, Has.Count.EqualTo(1));
        }

        [TestCase("{\"country_code\":\"RO\"}")]
        [TestCase("{\"country_code\":\"GB\"}")]
        [TestCase("{\"country_code\":\"FR\"}")]
        [TestCase("{\"country_code\":\"ro\"}")]
        [TestCase("{\"country_code\":\"Ro\"}")]
        [TestCase("{\"country_code\":\"DE\",\"extra\":\"ignored\"}")]
        [TestCase("{\"extra\":\"ignored\",\"country_code\":\"IT\"}")]
        [TestCase("{\"country_code\":\"  US  \"}")]
        public async Task GivenAnIpWhoIsResponse_WhenResolving_ThenCountryCodeIsReturnedVerbatim(
            string json)
        {
            string expected = json switch
            {
                "{\"country_code\":\"RO\"}" => "RO",
                "{\"country_code\":\"GB\"}" => "GB",
                "{\"country_code\":\"FR\"}" => "FR",
                "{\"country_code\":\"ro\"}" => "ro",
                "{\"country_code\":\"Ro\"}" => "Ro",
                "{\"country_code\":\"DE\",\"extra\":\"ignored\"}" => "DE",
                "{\"extra\":\"ignored\",\"country_code\":\"IT\"}" => "IT",
                _ => "  US  "
            };
            (GeolocationService service, _) = BuildService(
                _ => StubResponses.Json(json));

            string result = await service.GetCountryCodeAsync("203.0.113.10");

            Assert.That(result, Is.EqualTo(expected));
        }

        [TestCase("{}")]
        [TestCase("{\"country_code\":\"\"}")]
        [TestCase("{\"country_code\":null}")]
        [TestCase("{\"other_field\":\"x\"}")]
        [TestCase("null")]
        [TestCase("[]")]
        public async Task GivenAnEmptyIpWhoIsResponse_WhenResolving_ThenDefaultCountryIsReturned(
            string json)
        {
            (GeolocationService service, _) = BuildService(
                _ => StubResponses.Json(json));

            string result = await service.GetCountryCodeAsync("203.0.113.11");

            Assert.That(result, Is.EqualTo("GB"));
        }

        [Test]
        public async Task GivenAPublicIp_WhenResolving_ThenIpWhoIsEndpointIsCalledOnce()
        {
            (GeolocationService service, StubHttpClientFactory factory) = BuildService(
                _ => StubResponses.Json("{\"country_code\":\"US\"}"));

            await service.GetCountryCodeAsync("198.51.100.42");

            Assert.That(factory.RequestUris, Has.Count.EqualTo(1));
            Assert.That(
                factory.RequestUris[0]!.ToString(),
                Is.EqualTo("https://ipwho.is/198.51.100.42?fields=country_code"));
        }

        [Test]
        public async Task GivenAColonAddress_WhenResolving_ThenIpIsUrlEscapedInEndpoint()
        {
            (GeolocationService service, StubHttpClientFactory factory) = BuildService(
                _ => StubResponses.Json("{\"country_code\":\"US\"}"));

            await service.GetCountryCodeAsync("2001:db8::99");

            Assert.That(
                factory.RequestUris.Single()!.ToString(),
                Does.Contain("2001%3Adb8%3A%3A99"));
        }

        // ── Caching ───────────────────────────────────────────────────────────

        [Test]
        public async Task GivenTheSamePublicIpResolvedTwice_WhenResolving_ThenSecondCallUsesCache()
        {
            (GeolocationService service, StubHttpClientFactory factory) = BuildService(
                _ => StubResponses.Json("{\"country_code\":\"US\"}"));

            string first = await service.GetCountryCodeAsync("203.0.113.200");
            string second = await service.GetCountryCodeAsync("203.0.113.200");

            Assert.That(first, Is.EqualTo("US"));
            Assert.That(second, Is.EqualTo("US"));
            Assert.That(factory.RequestUris, Has.Count.EqualTo(1));
        }

        [Test]
        public async Task GivenDifferentPublicIps_WhenResolving_ThenEachIpFetches()
        {
            (GeolocationService service, StubHttpClientFactory factory) = BuildService(
                _ => StubResponses.Json("{\"country_code\":\"US\"}"));

            await service.GetCountryCodeAsync("203.0.113.201");
            await service.GetCountryCodeAsync("198.51.100.202");
            await service.GetCountryCodeAsync("203.0.113.201");

            Assert.That(factory.RequestUris, Has.Count.EqualTo(2));
        }

        [Test]
        public async Task GivenAPreSeededCacheEntry_WhenResolving_ThenCachedValueWinsWithoutHttp()
        {
            cache.Set("203.0.113.210", "FR", TimeSpan.FromHours(1));
            (GeolocationService service, StubHttpClientFactory factory) = BuildService(
                _ => StubResponses.Json("{\"country_code\":\"US\"}"));

            string result = await service.GetCountryCodeAsync("203.0.113.210");

            Assert.That(result, Is.EqualTo("FR"));
            Assert.That(factory.RequestUris, Is.Empty);
        }

        [Test]
        public async Task GivenAPrivateIpWithACachedEntry_WhenResolving_ThenRomaniaWinsOverCache()
        {
            cache.Set("192.168.0.50", "FR", TimeSpan.FromHours(1));
            (GeolocationService service, StubHttpClientFactory factory) = BuildService(
                _ => StubResponses.Json("{\"country_code\":\"US\"}"));

            string result = await service.GetCountryCodeAsync("192.168.0.50");

            Assert.That(result, Is.EqualTo("RO"));
            Assert.That(factory.RequestUris, Is.Empty);
        }

        [Test]
        public async Task GivenAnUnparseableIpWithACachedEntry_WhenResolving_ThenRomaniaWinsOverCache()
        {
            cache.Set("not-an-ip", "FR", TimeSpan.FromHours(1));
            (GeolocationService service, _) = BuildService(
                _ => StubResponses.Json("{\"country_code\":\"US\"}"));

            string result = await service.GetCountryCodeAsync("not-an-ip");

            Assert.That(result, Is.EqualTo("RO"));
        }

        // ── Failures ──────────────────────────────────────────────────────────

        [Test]
        public async Task GivenAnHttpServerError_WhenResolving_ThenDefaultIsReturnedAndFailureLogged()
        {
            (GeolocationService service, _) = BuildService(
                _ => StubResponses.Json(
                    "{\"success\":false}", HttpStatusCode.InternalServerError));

            string result = await service.GetCountryCodeAsync("203.0.113.203");

            Assert.That(result, Is.EqualTo("GB"));
            Assert.That(logger.Entries, Has.Count.EqualTo(1));
            Assert.That(logger.Entries[0], Does.Contain("FAILURE"));
            Assert.That(logger.Entries[0], Does.Contain("203.0.113.203"));
        }

        [Test]
        public async Task GivenAnHttpNotFound_WhenResolving_ThenDefaultIsReturnedAndFailureLogged()
        {
            (GeolocationService service, _) = BuildService(
                _ => StubResponses.Json("{}", HttpStatusCode.NotFound));

            string result = await service.GetCountryCodeAsync("203.0.113.215");

            Assert.That(result, Is.EqualTo("GB"));
            Assert.That(logger.Entries, Has.Count.EqualTo(1));
            Assert.That(logger.Entries[0], Does.Contain("FAILURE"));
        }

        [Test]
        public async Task GivenMalformedJson_WhenResolving_ThenDefaultIsReturnedAndFailureLogged()
        {
            (GeolocationService service, _) = BuildService(
                _ => StubResponses.Json("this is not json"));

            string result = await service.GetCountryCodeAsync("203.0.113.204");

            Assert.That(result, Is.EqualTo("GB"));
            Assert.That(logger.Entries, Has.Count.EqualTo(1));
            Assert.That(logger.Entries[0], Does.Contain("FAILURE"));
        }

        [Test]
        public async Task GivenAThrowingTransport_WhenResolving_ThenDefaultIsReturned()
        {
            (GeolocationService service, _) = BuildService(
                _ => throw new HttpRequestException("network is unavailable"));

            string result = await service.GetCountryCodeAsync("203.0.113.205");

            Assert.That(result, Is.EqualTo("GB"));
        }

        [Test]
        public async Task GivenAFailedResolution_WhenResolvingAgain_ThenRequestIsRetried()
        {
            int attempts = 0;
            (GeolocationService service, StubHttpClientFactory factory) = BuildService(_ =>
            {
                attempts++;
                return attempts == 1
                    ? StubResponses.Json("{}", HttpStatusCode.InternalServerError)
                    : StubResponses.Json("{\"country_code\":\"ES\"}");
            });

            string first = await service.GetCountryCodeAsync("203.0.113.220");
            string second = await service.GetCountryCodeAsync("203.0.113.220");

            Assert.That(first, Is.EqualTo("GB"));
            Assert.That(second, Is.EqualTo("ES"));
            Assert.That(factory.RequestUris, Has.Count.EqualTo(2));
        }

        [Test]
        public async Task GivenAnEmptyResponse_WhenResolvingTwice_ThenDefaultIsCached()
        {
            (GeolocationService service, StubHttpClientFactory factory) = BuildService(
                _ => StubResponses.Json("{}"));

            string first = await service.GetCountryCodeAsync("203.0.113.230");
            string second = await service.GetCountryCodeAsync("203.0.113.230");

            Assert.That(first, Is.EqualTo("GB"));
            Assert.That(second, Is.EqualTo("GB"));
            Assert.That(factory.RequestUris, Has.Count.EqualTo(1));
        }

        [Test]
        public async Task GivenNullIp_WhenResolving_ThenRomaniaAndNoException()
        {
            (GeolocationService service, StubHttpClientFactory factory) = BuildService(
                _ => StubResponses.Json("{\"country_code\":\"US\"}"));

            string result = await service.GetCountryCodeAsync(null!);

            Assert.That(result, Is.EqualTo("RO"));
            Assert.That(factory.RequestUris, Is.Empty);
        }

        private (GeolocationService, StubHttpClientFactory) BuildService(
            Func<HttpRequestMessage, HttpResponseMessage> responder)
        {
            StubHttpClientFactory factory = new(responder);
            GeolocationService service = new(factory, cache, logger);

            return (service, factory);
        }
    }
}
