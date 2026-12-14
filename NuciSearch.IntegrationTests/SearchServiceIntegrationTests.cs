using System;
using System.Globalization;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using NuciSearch.Services;

namespace NuciSearch.IntegrationTests
{
    [TestFixture]
    public sealed class SearchServiceIntegrationTests
    {
        private NuciSearchTestFactory factory = null!;

        [OneTimeSetUp]
        public void OneTimeSetUp() => factory = new NuciSearchTestFactory();

        [OneTimeTearDown]
        public void OneTimeTearDown() => factory.Dispose();

        private ISearchService Resolve()
            => factory.Services.GetRequiredService<ISearchService>();

        [TestCase("cats", "images",
            "https://duckduckgo.com/?iax=images&ia=images&q=cats")]
        [TestCase("ubuntu", "torrents",
            "https://yandex.com/search/?text=ubuntu%20Torrent")]
        [TestCase("cats", "videos", "https://yewtu.be/search?q=cats")]
        [TestCase("emag laptop", "auto", "https://emag.ro/search/laptop")]
        [TestCase("AAP-123", "auto",
            "https://worldpay.atlassian.net/browse/AAP-123")]
        [TestCase("Q42", "auto", "https://wikidata.org/wiki/Q42")]
        [TestCase("DE123456", "auto",
            "https://rally1.rallydev.com/#/search?keywords=DE123456")]
        [TestCase("100 USD in EUR", "auto",
            "https://duckduckgo.com/?q=100%20USD%20in%20EUR")]
        [TestCase("my ip", "auto", "https://duckduckgo.com/?q=my%20ip")]
        [TestCase("github NuciSearch", "auto",
            "https://search.brave.com/search?q=site%3Agithub.com%20NuciSearch")]
        public void GivenAQueryAndType_WhenResolvingSearchUrl_ThenRoutingMatches(
            string query, string searchType, string expectedUrl)
        {
            string result = Resolve().GetSearchUrl(query, searchType);

            if (expectedUrl.StartsWith(
                    "https://search.brave.com/search?q=site%3Agithub.com",
                    StringComparison.Ordinal))
            {
                result.Should().Match<string>(url =>
                    url == "https://search.brave.com/search?q=site%3Agithub.com%20NuciSearch" ||
                    url == "https://duckduckgo.com/?q=site%3Agithub.com%20NuciSearch");
            }
            else
            {
                result.Should().Be(expectedUrl);
            }
        }

        [Test]
        public void GivenEmptyQuery_WhenResolvingSearchUrl_ThenEmptyStringIsReturned()
            => Resolve().GetSearchUrl(string.Empty, "auto").Should().BeEmpty();

        [TestCase("   ")]
        [TestCase("\t")]
        [TestCase("\u200B")]
        public void GivenBlankQuery_WhenResolvingSearchUrl_ThenEmptyStringIsReturned(
            string query)
            => Resolve().GetSearchUrl(query, "auto").Should().BeEmpty();

        [Test]
        public void GivenNullQuery_WhenResolvingSearchUrl_ThenExceptionIsThrown()
            => ((Action)(() => Resolve().GetSearchUrl(null!, "auto")))
                .Should().Throw<NullReferenceException>();

        [Test]
        public void GivenUnknownSearchType_WhenResolvingSearchUrl_ThenAutoRoutingIsUsed()
            => Resolve().GetSearchUrl("emag laptop", "unknown-type")
                .Should().Be("https://emag.ro/search/laptop");

        [TestCase("IMAGES")]
        [TestCase("Images")]
        [TestCase("iMaGeS")]
        public void GivenUpperCasedSearchType_WhenResolving_ThenSameEngineIsUsed(string searchType)
            => Resolve().GetSearchUrl("cats", searchType)
                .Should().Be("https://duckduckgo.com/?iax=images&ia=images&q=cats");

        [Test]
        public void GivenSearchUrlResolution_WhenResolving_ThenStartedAndSuccessAreLogged()
        {
            factory.RecordingLogger.Clear();

            Resolve().GetSearchUrl("emag laptop", "auto");

            factory.RecordingLogger.Entries.Should().ContainSingle(entry =>
                entry.Contains("STARTED", StringComparison.Ordinal));
            factory.RecordingLogger.Entries.Should().ContainSingle(entry =>
                entry.Contains("SUCCESS", StringComparison.Ordinal));
        }

        [Test]
        public void GivenSearchUrlResolution_WhenResolving_ThenUrlIsLogged()
        {
            factory.RecordingLogger.Clear();

            Resolve().GetSearchUrl("emag laptop", "auto");

            factory.RecordingLogger.Entries.Should().ContainSingle(entry =>
                entry.Contains("https://emag.ro/search/laptop", StringComparison.Ordinal));
        }

        [TestCase("emag laptop", "auto", "https://emag.ro/search/laptop")]
        [TestCase("cats", "images",
            "https://duckduckgo.com/?iax=images&ia=images&q=cats")]
        [TestCase("Q42", "auto", "https://wikidata.org/wiki/Q42")]
        public void GivenAQuery_WhenResolvingSearchUrlRepeatedly_ThenResultIsStable(
            string query, string searchType, string expectedUrl)
        {
            ISearchService searchService = Resolve();

            searchService.GetSearchUrl(query, searchType).Should().Be(expectedUrl);
            searchService.GetSearchUrl(query, searchType).Should().Be(expectedUrl);
            searchService.GetSearchUrl(query, searchType).Should().Be(expectedUrl);
        }

        [Test]
        public void GivenTextSearch_WhenResolvingSearchUrl_ThenBraveOrDuckDuckGoIsReturned()
        {
            string result = Resolve().GetSearchUrl("cats", "text");

            result.Should().Match<string>(url =>
                url.StartsWith("https://search.brave.com/search?q=") ||
                url.StartsWith("https://duckduckgo.com/?q="));
        }

        [Test]
        public void GivenMinecraftTextSearch_WhenResolving_ThenFandomBlacklistIsApplied()
            => Resolve().GetSearchUrl("minecraft building", "text")
                .Should().Contain("fandom");

        [Test]
        public void GivenGtaTextSearch_WhenResolving_ThenRequestedBlacklistsAreApplied()
        {
            string result = Resolve().GetSearchUrl("gta mission guide", "text");

            result.Should().Contain("grandtheftwiki.com")
                .And.Contain("wikigta.org")
                .And.Contain("neoseeker.com")
                .And.Contain("rockstargames.fandom.com")
                .And.Contain("gta5wiki.com");
        }

        [TestCase("london", "maps", "https://google.co.uk/maps/search/london", "en-GB")]
        [TestCase("london", "maps", "https://google.ro/maps/search/london", "ro-RO")]
        [TestCase("ikea chair", "auto",
            "https://ikea.com/gb/en/search/?q=chair", "en-GB")]
        [TestCase("ikea scaun", "auto",
            "https://ikea.com/ro/ro/search/?q=scaun", "ro-RO")]
        public void GivenACulture_WhenResolvingSearchUrl_ThenCultureAwareUrlIsReturned(
            string query, string searchType, string expectedUrl, string culture)
        {
            CultureInfo previousCulture = CultureInfo.CurrentUICulture;
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(culture);

            try
            {
                Resolve().GetSearchUrl(query, searchType).Should().Be(expectedUrl);
            }
            finally
            {
                CultureInfo.CurrentUICulture = previousCulture;
            }
        }
    }
}
