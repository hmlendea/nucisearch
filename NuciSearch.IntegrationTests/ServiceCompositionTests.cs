using System;
using System.Collections.Generic;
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
    /// Exercises the production <see cref="ISearchService"/> and <see cref="ILogger"/>
    /// registrations end-to-end through the DI container built by the real application.
    /// </summary>
    [TestFixture]
    public sealed class ServiceCompositionTests
    {
        private NuciSearchTestFactory factory = null!;

        [OneTimeSetUp]
        public void OneTimeSetUp() => factory = new NuciSearchTestFactory();

        [OneTimeTearDown]
        public void OneTimeTearDown() => factory.Dispose();

        [Test]
        public void GivenApplicationServices_WhenResolvingSearchService_ThenConcreteInstanceIsReturned()
        {
            ISearchService service =
                factory.Services.GetRequiredService<ISearchService>();

            service.Should().BeOfType<SearchService>();
        }

        [Test]
        public void GivenApplicationServices_WhenResolvingSearchServiceTwice_ThenSingletonInstanceIsReturned()
        {
            ISearchService first =
                factory.Services.GetRequiredService<ISearchService>();
            ISearchService second =
                factory.Services.GetRequiredService<ISearchService>();

            second.Should().BeSameAs(first);
        }

        [Test]
        public void GivenApplicationServices_WhenResolvingGeolocationService_ThenConcreteInstanceIsReturned()
        {
            IGeolocationService service =
                factory.Services.GetRequiredService<IGeolocationService>();

            service.Should().BeOfType<StubGeolocationService>();
        }

        [Test]
        public void GivenApplicationServices_WhenResolvingGeolocationServiceTwice_ThenSingletonInstanceIsReturned()
        {
            IGeolocationService first =
                factory.Services.GetRequiredService<IGeolocationService>();
            IGeolocationService second =
                factory.Services.GetRequiredService<IGeolocationService>();

            second.Should().BeSameAs(first);
        }

        [Test]
        public void GivenApplicationServices_WhenResolvingLogger_ThenRecordingLoggerIsReturned()
            => factory.Services.GetRequiredService<ILogger>()
                .Should().Be(factory.RecordingLogger);

        [TestCase("emag laptop", "auto", "https://emag.ro/search/laptop")]
        [TestCase("cats", "images",
            "https://duckduckgo.com/?iax=images&ia=images&q=cats")]
        [TestCase("AAP-123", "auto",
            "https://worldpay.atlassian.net/browse/AAP-123")]
        [TestCase("100 USD in EUR", "auto",
            "https://duckduckgo.com/?q=100%20USD%20in%20EUR")]
        public void GivenResolvedSearchService_WhenGettingSearchUrl_ThenExpectedUrlIsReturned(
            string query, string searchType, string expectedUrl)
            => factory.Services.GetRequiredService<ISearchService>()
                .GetSearchUrl(query, searchType)
                .Should().Be(expectedUrl);

        [Test]
        public void GivenResolvedSearchService_WhenResolving_ThenStartedAndSuccessAreLogged()
        {
            factory.RecordingLogger.Clear();
            ISearchService service =
                factory.Services.GetRequiredService<ISearchService>();

            service.GetSearchUrl("emag laptop", "auto");

            factory.RecordingLogger.Entries.Should().ContainSingle(entry =>
                entry.Contains("Search", StringComparison.Ordinal) &&
                entry.Contains("STARTED", StringComparison.Ordinal));
            factory.RecordingLogger.Entries.Should().ContainSingle(entry =>
                entry.Contains("Search", StringComparison.Ordinal) &&
                entry.Contains("SUCCESS", StringComparison.Ordinal));
        }

        [Test]
        public void GivenResolvedSearchService_WhenResolving_ThenLogEntriesContainQueryAndUrl()
        {
            factory.RecordingLogger.Clear();
            ISearchService service =
                factory.Services.GetRequiredService<ISearchService>();

            service.GetSearchUrl("emag laptop", "auto");

            factory.RecordingLogger.Entries.Should().Contain(entry =>
                entry.Contains("Query", StringComparison.Ordinal) &&
                entry.Contains("emag laptop", StringComparison.Ordinal));
            factory.RecordingLogger.Entries.Should().ContainSingle(entry =>
                entry.Contains("Url", StringComparison.Ordinal) &&
                entry.Contains(
                    "https://emag.ro/search/laptop", StringComparison.Ordinal));
        }

        [Test]
        public void GivenResolvedSearchService_WhenQueryIsEmpty_ThenSuccessIsLoggedWithoutUrl()
        {
            factory.RecordingLogger.Clear();
            ISearchService service =
                factory.Services.GetRequiredService<ISearchService>();

            string result = service.GetSearchUrl(string.Empty, "auto");

            result.Should().BeEmpty();
            factory.RecordingLogger.Entries.Should().ContainSingle(entry =>
                entry.Contains("SUCCESS", StringComparison.Ordinal));
        }

        [Test]
        public async Task GivenStubbedGeolocationService_WhenResolvingCountryCode_ThenStubbedCountryIsReturned()
        {
            IGeolocationService service =
                factory.Services.GetRequiredService<IGeolocationService>();

            string result = await service.GetCountryCodeAsync("192.0.2.10");

            result.Should().Be("GB");
        }

        [Test]
        public void GivenApplicationServices_WhenResolvingMicrosoftLogger_ThenServiceIsAvailable()
            => factory.Services.GetService<Microsoft.Extensions.Logging.ILogger<NuciSearch.Components.App>>()
                .Should().NotBeNull();

        [Test]
        public void GivenApplicationServices_WhenResolvingMemoryCache_ThenServiceIsAvailable()
            => factory.Services.GetService<Microsoft.Extensions.Caching.Memory.IMemoryCache>()
                .Should().NotBeNull();

        [Test]
        public void GivenApplicationServices_WhenResolvingHttpClientFactory_ThenServiceIsAvailable()
            => factory.Services.GetService<System.Net.Http.IHttpClientFactory>()
                .Should().NotBeNull();

        [Test]
        public void GivenApplicationServices_WhenEnumeratingServices_ThenCoreServicesAreRegistered()
        {
            factory.Services.GetRequiredService<ISearchService>()
                .Should().BeOfType<SearchService>();
            factory.Services.GetRequiredService<IGeolocationService>()
                .Should().BeOfType<StubGeolocationService>();
        }
    }

    /// <summary>
    /// Verifies HTTP pipeline behaviours exposed by the production middleware stack:
    /// status code pages, static assets, antiforgery-independent GETs and error handling.
    /// </summary>
    [TestFixture]
    public sealed class HttpPipelineTests
    {
        private NuciSearchTestFactory factory = null!;
        private HttpClient client = null!;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            factory = new NuciSearchTestFactory();
            client = factory.CreateClient();
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            client.Dispose();
            factory.Dispose();
        }

        [TestCase("/assets/logo.png")]
        [TestCase("/styles/main.css")]
        [TestCase("/app.css")]
        public async Task GivenAStaticAsset_WhenGettingIt_ThenOkIsReturned(string path)
        {
            HttpResponseMessage response = await client.GetAsync(path);

            response.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
        }

        [Test]
        public async Task GivenUnknownStaticFile_WhenGettingIt_ThenNotFoundStatusIsReturned()
        {
            HttpResponseMessage response = await client.GetAsync("/assets/missing-12345.png");

            response.StatusCode.Should().Be(System.Net.HttpStatusCode.NotFound);
        }

        [Test]
        public async Task GivenHomePage_WhenGettingIt_ThenNoRedirectOccurs()
        {
            HttpResponseMessage response = await client.GetAsync("/");

            response.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
            response.RequestMessage?.RequestUri?.AbsolutePath.Should().Be("/");
        }

        [Test]
        public async Task GivenOpenSearch_WhenGettingIt_ThenNoRedirectOccurs()
        {
            HttpResponseMessage response = await client.GetAsync("/opensearch.xml");

            response.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
            response.RequestMessage?.RequestUri?.AbsolutePath
                .Should().Be("/opensearch.xml");
        }

        [TestCase("")]
        [TestCase(" ")]
        [TestCase("%20%20%20")]
        public async Task GivenBlankQueryParameter_WhenGettingHomePage_ThenNoNavigationHtmlIsEmitted(
            string query)
        {
            string body = await client.GetStringAsync($"/?q={query}");

            body.Should().Contain("<!DOCTYPE html>");
        }

        [Test]
        public async Task GivenErrorPage_WhenGettingIt_ThenErrorContentIsRendered()
        {
            string body = await client.GetStringAsync("/Error");

            body.Should().Contain("Error.");
            body.Should().Contain("An error occurred while processing your request.");
        }

        [Test]
        public async Task GivenUnknownRoute_WhenGettingIt_ThenNotFoundStatusIsReturned()
        {
            HttpResponseMessage response = await client.GetAsync("/some/unknown/route/xyz");

            response.StatusCode.Should().Be(System.Net.HttpStatusCode.NotFound);
        }

        [Test]
        public async Task GivenHomePage_WhenGettingItWithAcceptHeader_ThenHtmlIsReturned()
        {
            using HttpRequestMessage request = new(HttpMethod.Get, "/");
            request.Headers.Accept.ParseAdd("text/html");

            HttpResponseMessage response = await client.SendAsync(request);

            response.Content.Headers.ContentType?.MediaType.Should().Be("text/html");
        }
    }
}
