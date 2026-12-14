using System;
using System.Net.Http;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using NuciLog.Core;
using NuciSearch.Services;

namespace NuciSearch.IntegrationTests
{
    /// <summary>
    /// Exercises the real <see cref="IGeolocationService"/> pipeline through DI and a
    /// stubbed HTTP transport, including caching and failure fallbacks.
    /// </summary>
    [TestFixture]
    public sealed class RealGeolocationServiceTests
    {
        private NuciSearchTestFactory factory = null!;

        [OneTimeSetUp]
        public void OneTimeSetUp() => factory = new NuciSearchTestFactory("GB", useRealGeolocation: true);

        [OneTimeTearDown]
        public void OneTimeTearDown() => factory.Dispose();

        [SetUp]
        public void SetUp()
        {
            factory.Handler.RequestUris.Clear();
            factory.RecordingLogger.Clear();
        }

        [TestCase("127.0.0.1")]
        [TestCase("::1")]
        [TestCase("192.168.0.1")]
        [TestCase("192.168.255.255")]
        [TestCase("10.0.0.1")]
        [TestCase("10.255.255.255")]
        [TestCase("172.16.0.1")]
        [TestCase("172.31.255.255")]
        public async Task GivenAPrivateOrLoopbackIp_WhenResolvingCountryCode_ThenRomaniaIsReturnedWithoutHttp(
            string ipAddress)
        {
            IGeolocationService geolocation =
                factory.Services.GetRequiredService<IGeolocationService>();

            string result = await geolocation.GetCountryCodeAsync(ipAddress);

            result.Should().Be("RO");
            factory.Handler.RequestUris.Should().BeEmpty();
        }

        [TestCase("")]
        [TestCase("not-an-ip")]
        [TestCase("999.999.999.999")]
        [TestCase("example.com")]
        public async Task GivenAnUnparseableIp_WhenResolvingCountryCode_ThenRomaniaIsReturnedWithoutHttp(
            string ipAddress)
        {
            IGeolocationService geolocation =
                factory.Services.GetRequiredService<IGeolocationService>();

            string result = await geolocation.GetCountryCodeAsync(ipAddress);

            result.Should().Be("RO");
            factory.Handler.RequestUris.Should().BeEmpty();
        }

        [TestCase("172.15.0.1")]
        [TestCase("172.32.0.1")]
        [TestCase("11.0.0.1")]
        [TestCase("192.167.0.1")]
        [TestCase("8.8.8.8")]
        [TestCase("1.1.1.1")]
        [TestCase("203.0.113.7")]
        [TestCase("198.51.100.9")]
        [TestCase("2001:db8::1")]
        public async Task GivenAPublicIp_WhenResolvingCountryCode_ThenCountryCodeFromIpWhoIsIsReturned(
            string ipAddress)
        {
            factory.Handler.RespondWith(StubHttp.Json("{\"country_code\":\"US\"}"));
            IGeolocationService geolocation =
                factory.Services.GetRequiredService<IGeolocationService>();

            string result = await geolocation.GetCountryCodeAsync(ipAddress);

            result.Should().Be("US");
            factory.Handler.RequestUris.Should().ContainSingle();
        }

        [TestCase("{\"country_code\":\"RO\"}", "RO", "203.0.113.90")]
        [TestCase("{\"country_code\":\"GB\"}", "GB", "203.0.113.91")]
        [TestCase("{\"country_code\":\"FR\"}", "FR", "203.0.113.92")]
        [TestCase("{\"country_code\":\"ro\"}", "ro", "203.0.113.93")]
        [TestCase("{}", "GB", "203.0.113.94")]
        [TestCase("{\"country_code\":\"\"}", "GB", "203.0.113.95")]
        [TestCase("{\"other_field\":\"x\"}", "GB", "203.0.113.96")]
        [TestCase("null", "GB", "203.0.113.97")]
        public async Task GivenAnIpWhoIsResponse_WhenResolvingCountryCode_ThenMappedCountryIsReturned(
            string json, string expectedCountryCode, string ipAddress)
        {
            factory.Handler.RespondWith(StubHttp.Json(json));
            IGeolocationService geolocation =
                factory.Services.GetRequiredService<IGeolocationService>();

            string result = await geolocation.GetCountryCodeAsync(ipAddress);

            result.Should().Be(expectedCountryCode);
        }

        [Test]
        public async Task GivenAPublicIp_WhenResolvingCountryCode_ThenIpWhoIsEndpointIsCalled()
        {
            factory.Handler.RespondWith(StubHttp.Json("{\"country_code\":\"US\"}"));
            IGeolocationService geolocation =
                factory.Services.GetRequiredService<IGeolocationService>();

            await geolocation.GetCountryCodeAsync("198.51.100.42");

            factory.Handler.RequestUris.Should().ContainSingle(uri =>
                uri!.ToString().Contains(
                    "https://ipwho.is/198.51.100.42?fields=country_code",
                    StringComparison.Ordinal));
        }

        [Test]
        public async Task GivenSameIpResolvedTwice_WhenResolving_ThenSecondCallUsesCache()
        {
            factory.Handler.RespondWith(StubHttp.Json("{\"country_code\":\"US\"}"));
            IGeolocationService geolocation =
                factory.Services.GetRequiredService<IGeolocationService>();

            string first = await geolocation.GetCountryCodeAsync("203.0.113.200");
            string second = await geolocation.GetCountryCodeAsync("203.0.113.200");

            first.Should().Be("US");
            second.Should().Be("US");
            factory.Handler.RequestUris.Should().ContainSingle();
        }

        [Test]
        public async Task GivenDifferentPublicIps_WhenResolving_ThenEachFetches()
        {
            factory.Handler.RespondWith(StubHttp.Json("{\"country_code\":\"US\"}"));
            IGeolocationService geolocation =
                factory.Services.GetRequiredService<IGeolocationService>();

            await geolocation.GetCountryCodeAsync("203.0.113.201");
            await geolocation.GetCountryCodeAsync("198.51.100.202");

            factory.Handler.RequestUris.Should().HaveCount(2);
        }

        [Test]
        public async Task GivenHttpServerError_WhenResolvingCountryCode_ThenDefaultIsReturnedAndFailureIsLogged()
        {
            factory.Handler.RespondWith(
                StubHttp.Json("{\"success\":false}", System.Net.HttpStatusCode.InternalServerError));
            IGeolocationService geolocation =
                factory.Services.GetRequiredService<IGeolocationService>();

            string result = await geolocation.GetCountryCodeAsync("203.0.113.203");

            result.Should().Be("GB");
            factory.RecordingLogger.Entries.Should().ContainSingle(entry =>
                entry.Contains("FAILURE", StringComparison.Ordinal));
        }

        [Test]
        public async Task GivenMalformedJson_WhenResolvingCountryCode_ThenDefaultIsReturned()
        {
            factory.Handler.RespondWith(StubHttp.Json("this is not json"));
            IGeolocationService geolocation =
                factory.Services.GetRequiredService<IGeolocationService>();

            string result = await geolocation.GetCountryCodeAsync("203.0.113.204");

            result.Should().Be("GB");
        }

        [TestCase("127.0.0.1")]
        [TestCase("::1")]
        [TestCase("192.168.1.1")]
        [TestCase("10.1.2.3")]
        [TestCase("172.20.0.5")]
        [TestCase("")]
        public async Task GivenAPrivateIp_WhenLocalisingOpenSearch_ThenDefaultDescriptionIsServed(
            string ipAddress)
        {
            HttpClient client = factory.CreateClient(ipAddress);

            string body = await client.GetStringAsync("/opensearch.xml");

            body.Should().Contain("Search the web with NuciSearch");
        }

        [Test]
        public async Task GivenAProfiledPublicIp_WhenLocalisingOpenSearch_ThenDefaultDescriptionIsServed()
        {
            factory.Handler.RespondWith(StubHttp.Json("{\"country_code\":\"RO\"}"));
            HttpClient client = factory.CreateClient("203.0.113.205");

            string body = await client.GetStringAsync("/opensearch.xml");

            body.Should().Contain("Search the web with NuciSearch");
        }

        [Test]
        public async Task GivenAProfiledNonRomanianIp_WhenLocalisingOpenSearch_ThenEnglishDescriptionIsServed()
        {
            factory.Handler.RespondWith(StubHttp.Json("{\"country_code\":\"CA\"}"));
            HttpClient client = factory.CreateClient("203.0.113.206");

            string body = await client.GetStringAsync("/opensearch.xml");

            body.Should().Contain("Search the web with NuciSearch");
        }
    }

}
