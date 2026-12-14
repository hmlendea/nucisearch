using System;
using Moq;
using NuciLog.Core;
using NuciText.Obfuscation;
using NUnit.Framework;
using NuciSearch.Services;

namespace NuciSearch.UnitTests.Services
{
    [TestFixture]
    public sealed class SearchServiceTests
    {
        private SearchService searchService;

        [SetUp]
        public void SetUp()
        {
            Mock<ILogger> loggerMock = new();
            searchService = new SearchService(loggerMock.Object);
        }

        // ── Empty / whitespace ────────────────────────────────────────────────

        [Test]
        public void GivenEmptyQuery_WhenGettingSearchUrl_ThenReturnsEmptyString()
            => Assert.That(
                searchService.GetSearchUrl(string.Empty, "auto"),
                Is.Empty);

        [Test]
        public void GivenWhitespaceOnlyQuery_WhenGettingSearchUrl_ThenReturnsEmptyString()
            => Assert.That(
                searchService.GetSearchUrl("   ", "auto"),
                Is.Empty);

        // ── Search types ──────────────────────────────────────────────────────

        [Test]
        public void GivenImagesSearchType_WhenGettingSearchUrl_ThenReturnsDuckDuckGoImagesUrl()
            => Assert.That(
                searchService.GetSearchUrl("cats", "images"),
                Is.EqualTo("https://duckduckgo.com/?iax=images&ia=images&q=cats"));

        [Test]
        public void GivenImagesSearchTypeUpperCase_WhenGettingSearchUrl_ThenReturnsDuckDuckGoImagesUrl()
            => Assert.That(
                searchService.GetSearchUrl("cats", "IMAGES"),
                Is.EqualTo("https://duckduckgo.com/?iax=images&ia=images&q=cats"));

        [Test]
        [SetUICulture("ro-RO")]
        public void GivenMapsSearchType_WhenGettingSearchUrl_ThenReturnsGoogleRoMapsUrl()
            => Assert.That(
                searchService.GetSearchUrl("london", "maps"),
                Is.EqualTo("https://google.ro/maps/search/london"));

        [Test]
        [SetUICulture("en-GB")]
        public void GivenMapsSearchType_WhenGettingSearchUrl_ThenReturnsGoogleCoUkMapsUrl()
            => Assert.That(
                searchService.GetSearchUrl("london", "maps"),
                Is.EqualTo("https://google.co.uk/maps/search/london"));

        [Test]
        public void GivenTorrentsSearchType_WhenGettingSearchUrl_ThenReturnsYandexTorrentsUrl()
            => Assert.That(
                searchService.GetSearchUrl("ubuntu", "torrents"),
                Is.EqualTo("https://yandex.com/search/?text=ubuntu%20Torrent"));

        [Test]
        public void GivenVideosSearchType_WhenGettingSearchUrl_ThenReturnsYewtubeUrl()
            => Assert.That(
                searchService.GetSearchUrl("cats", "videos"),
                Is.EqualTo("https://yewtu.be/search?q=cats"));

        [Test]
        public void GivenTextSearchType_WhenGettingSearchUrl_ThenReturnsBraveOrDuckDuckGoUrl()
            => Assert.That(
                searchService.GetSearchUrl("cats", "text"),
                Does.StartWith("https://search.brave.com/search?q=")
                    .Or.StartWith("https://duckduckgo.com/?q="));

        [Test]
        public void GivenSingleWordQuery_WhenGettingSearchUrl_ThenReturnsTextSearchUrl()
            => Assert.That(
                searchService.GetSearchUrl("cats", "auto"),
                Does.StartWith("https://search.brave.com/search?q=")
                    .Or.StartWith("https://duckduckgo.com/?q="));

        [TestCase("logo")]
        [TestCase("portrait")]
        [TestCase("image")]
        [TestCase("wallpaper")]
        [TestCase("background")]
        [TestCase("picture")]
        [TestCase("photo")]
        [TestCase("photos")]
        [TestCase("photograph")]
        [TestCase("photographs")]
        [TestCase("illustration")]
        [TestCase("illustrations")]
        [TestCase("icon")]
        [TestCase("icons")]
        [TestCase("clipart")]
        [TestCase("thumbnail")]
        [TestCase("thumbnails")]
        [TestCase("LOGO")]
        public void GivenAnAutomaticImageIntentQuery_WhenGettingSearchUrl_ThenReturnsDuckDuckGoImagesUrl(
            string imageKeyword)
            => Assert.That(
                searchService.GetSearchUrl($"NuciSearch {imageKeyword}", "auto"),
                Is.EqualTo(
                    $"https://duckduckgo.com/?iax=images&ia=images&q=NuciSearch%20{imageKeyword}"));

        // ── WikiData ──────────────────────────────────────────────────────────

        [Test]
        public void GivenWikiDataQuery_WhenGettingSearchUrl_ThenReturnsWikiDataUrl()
            => Assert.That(
                searchService.GetSearchUrl("Q20717572", "auto"),
                Is.EqualTo("https://wikidata.org/wiki/Q20717572"));

        [Test]
        public void GivenWikiDataQuerySingleDigit_WhenGettingSearchUrl_ThenReturnsWikiDataUrl()
            => Assert.That(
                searchService.GetSearchUrl("Q1", "auto"),
                Is.EqualTo("https://wikidata.org/wiki/Q1"));

        [Test]
        public void GivenLowercaseWikiDataQuery_WhenGettingSearchUrl_ThenReturnsWikiDataUrlUppercased()
            => Assert.That(
                searchService.GetSearchUrl("q42", "auto"),
                Is.EqualTo("https://wikidata.org/wiki/Q42"));

        [Test]
        public void GivenWikiDataKeyword_WhenGettingSearchUrl_ThenReturnsWikiDataSearchUrl()
            => Assert.That(
                searchService.GetSearchUrl("wikidata Douglas Adams", "auto"),
                Is.EqualTo("https://wikidata.org/w/index.php?search=Douglas%20Adams"));

        [Test]
        public void GivenWikiDataKeywordUpperCase_WhenGettingSearchUrl_ThenReturnsWikiDataSearchUrl()
            => Assert.That(
                searchService.GetSearchUrl("WIKIDATA Douglas Adams", "auto"),
                Is.EqualTo("https://wikidata.org/w/index.php?search=Douglas%20Adams"));

        // ── Jira ──────────────────────────────────────────────────────────────

        [Test]
        public void GivenJiraAapQuery_WhenGettingSearchUrl_ThenReturnsJiraUrl()
            => Assert.That(
                searchService.GetSearchUrl("AAP-123", "auto"),
                Is.EqualTo("https://worldpay.atlassian.net/browse/AAP-123"));

        [Test]
        public void GivenJiraAvQuery_WhenGettingSearchUrl_ThenReturnsJiraUrl()
            => Assert.That(
                searchService.GetSearchUrl("AV-456", "auto"),
                Is.EqualTo("https://worldpay.atlassian.net/browse/AV-456"));

        [Test]
        public void GivenJiraAndQuery_WhenGettingSearchUrl_ThenReturnsJiraUrl()
            => Assert.That(
                searchService.GetSearchUrl("AND-789", "auto"),
                Is.EqualTo("https://worldpay.atlassian.net/browse/AND-789"));

        [Test]
        public void GivenJiraCpQuery_WhenGettingSearchUrl_ThenReturnsJiraUrl()
            => Assert.That(
                searchService.GetSearchUrl("CP-1", "auto"),
                Is.EqualTo("https://worldpay.atlassian.net/browse/CP-1"));

        [Test]
        public void GivenLowercaseJiraQuery_WhenGettingSearchUrl_ThenReturnsJiraUrlUppercased()
            => Assert.That(
                searchService.GetSearchUrl("aap-123", "auto"),
                Is.EqualTo("https://worldpay.atlassian.net/browse/AAP-123"));

        // ── Rally ─────────────────────────────────────────────────────────────

        [Test]
        public void GivenRallyDeQuery_WhenGettingSearchUrl_ThenReturnsRallyUrl()
            => Assert.That(
                searchService.GetSearchUrl("DE123456", "auto"),
                Is.EqualTo("https://rally1.rallydev.com/#/search?keywords=DE123456"));

        [Test]
        public void GivenRallyFQuery_WhenGettingSearchUrl_ThenReturnsRallyUrl()
            => Assert.That(
                searchService.GetSearchUrl("F1234567", "auto"),
                Is.EqualTo("https://rally1.rallydev.com/#/search?keywords=F1234567"));

        [Test]
        public void GivenRallyUsQuery_WhenGettingSearchUrl_ThenReturnsRallyUrl()
            => Assert.That(
                searchService.GetSearchUrl("US12345678", "auto"),
                Is.EqualTo("https://rally1.rallydev.com/#/search?keywords=US12345678"));

        [Test]
        public void GivenRallyDeQueryWith8Digits_WhenGettingSearchUrl_ThenReturnsRallyUrl()
            => Assert.That(
                searchService.GetSearchUrl("DE12345678", "auto"),
                Is.EqualTo("https://rally1.rallydev.com/#/search?keywords=DE12345678"));

        [Test]
        public void GivenRallyFQueryWith6Digits_WhenGettingSearchUrl_ThenReturnsRallyUrl()
            => Assert.That(
                searchService.GetSearchUrl("F123456", "auto"),
                Is.EqualTo("https://rally1.rallydev.com/#/search?keywords=F123456"));

        [Test]
        public void GivenRallyUsQueryWith6Digits_WhenGettingSearchUrl_ThenReturnsRallyUrl()
            => Assert.That(
                searchService.GetSearchUrl("US123456", "auto"),
                Is.EqualTo("https://rally1.rallydev.com/#/search?keywords=US123456"));

        // ── Currency conversion ───────────────────────────────────────────────

        [Test]
        public void GivenCurrencyQuery_WhenGettingSearchUrl_ThenReturnsDuckDuckGoUrl()
            => Assert.That(
                searchService.GetSearchUrl("100 USD in EUR", "auto"),
                Is.EqualTo("https://duckduckgo.com/?q=100%20USD%20in%20EUR"));

        [Test]
        public void GivenCurrencyQueryWithToKeyword_WhenGettingSearchUrl_ThenReturnsDuckDuckGoUrl()
            => Assert.That(
                searchService.GetSearchUrl("200 USD to RON", "auto"),
                Is.EqualTo("https://duckduckgo.com/?q=200%20USD%20to%20RON"));

        [Test]
        public void GivenCurrencyQueryWithLei_WhenGettingSearchUrl_ThenNormalisesLeiToRon()
            => Assert.That(
                searchService.GetSearchUrl("100 lei in euro", "auto"),
                Is.EqualTo("https://duckduckgo.com/?q=100%20RON%20in%20EUR"));

        [Test]
        public void GivenCurrencyQueryWithDollars_WhenGettingSearchUrl_ThenNormalisesToUsd()
            => Assert.That(
                searchService.GetSearchUrl("50 dollars in EUR", "auto"),
                Is.EqualTo("https://duckduckgo.com/?q=50%20USD%20in%20EUR"));

        [Test]
        public void GivenCurrencyQueryWithRomanianInPreposition_WhenGettingSearchUrl_ThenNormalisesIn()
            => Assert.That(
                searchService.GetSearchUrl("100 RON \u00een EUR", "auto"),
                Is.EqualTo("https://duckduckgo.com/?q=100%20RON%20in%20EUR"));

        [Test]
        public void GivenCurrencyQueryWithEuros_WhenGettingSearchUrl_ThenNormalisesToEur()
            => Assert.That(
                searchService.GetSearchUrl("50 euros in USD", "auto"),
                Is.EqualTo("https://duckduckgo.com/?q=50%20EUR%20in%20USD"));

        [Test]
        public void GivenCurrencyQueryWithEuro_WhenGettingSearchUrl_ThenNormalisesToEur()
            => Assert.That(
                searchService.GetSearchUrl("200 euro in RON", "auto"),
                Is.EqualTo("https://duckduckgo.com/?q=200%20EUR%20in%20RON"));

        [Test]
        public void GivenCurrencyQueryWithLira_WhenGettingSearchUrl_ThenNormalisesToGbp()
            => Assert.That(
                searchService.GetSearchUrl("100 lira in RON", "auto"),
                Is.EqualTo("https://duckduckgo.com/?q=100%20GBP%20in%20RON"));

        [Test]
        public void GivenCurrencyQueryWithDolari_WhenGettingSearchUrl_ThenNormalisesToUsd()
            => Assert.That(
                searchService.GetSearchUrl("100 dolari in EUR", "auto"),
                Is.EqualTo("https://duckduckgo.com/?q=100%20USD%20in%20EUR"));

        [Test]
        public void GivenCurrencyQueryWithDecimalAmount_WhenGettingSearchUrl_ThenReturnsDuckDuckGoUrl()
            => Assert.That(
                searchService.GetSearchUrl("61.3 USD in EUR", "auto"),
                Is.EqualTo("https://duckduckgo.com/?q=61.3%20USD%20in%20EUR"));

        [Test]
        public void GivenCurrencyQueryWithThousandsSeparator_WhenGettingSearchUrl_ThenReturnsDuckDuckGoUrl()
            => Assert.That(
                searchService.GetSearchUrl("1,000 USD in EUR", "auto"),
                Is.EqualTo("https://duckduckgo.com/?q=1%2C000%20USD%20in%20EUR"));

        // ── IP address ────────────────────────────────────────────────────────

        [Test]
        public void GivenMyIpAddressQuery_WhenGettingSearchUrl_ThenReturnsDuckDuckGoUrl()
            => Assert.That(
                searchService.GetSearchUrl("my ip address", "auto"),
                Is.EqualTo("https://duckduckgo.com/?q=my%20ip%20address"));

        [Test]
        public void GivenMyIpQuery_WhenGettingSearchUrl_ThenReturnsDuckDuckGoUrl()
            => Assert.That(
                searchService.GetSearchUrl("my ip", "auto"),
                Is.EqualTo("https://duckduckgo.com/?q=my%20ip"));

        [Test]
        public void GivenCurrentIpQuery_WhenGettingSearchUrl_ThenReturnsDuckDuckGoUrl()
            => Assert.That(
                searchService.GetSearchUrl("current ip", "auto"),
                Is.EqualTo("https://duckduckgo.com/?q=current%20ip"));

        [Test]
        public void GivenCurrentIpAddressQuery_WhenGettingSearchUrl_ThenReturnsDuckDuckGoUrl()
            => Assert.That(
                searchService.GetSearchUrl("current ip address", "auto"),
                Is.EqualTo("https://duckduckgo.com/?q=current%20ip%20address"));

        [Test]
        public void GivenUppercaseMyIpQuery_WhenGettingSearchUrl_ThenReturnsDuckDuckGoUrl()
            => Assert.That(
                searchService.GetSearchUrl("MY IP", "auto"),
                Is.EqualTo("https://duckduckgo.com/?q=MY%20IP"));

        [Test]
        public void GivenUppercaseCurrentIpQuery_WhenGettingSearchUrl_ThenReturnsDuckDuckGoUrl()
            => Assert.That(
                searchService.GetSearchUrl("CURRENT IP", "auto"),
                Is.EqualTo("https://duckduckgo.com/?q=CURRENT%20IP"));

        // ── Keyword redirects ─────────────────────────────────────────────────

        [Test]
        public void GivenAliExpressKeyword_WhenGettingSearchUrl_ThenReturnsAliExpressUrl()
            => Assert.That(
                searchService.GetSearchUrl("aliexpress blue shoes", "auto"),
                Is.EqualTo(
                    "https://www.aliexpress.com/w/wholesale-blue-shoes.html"
                    + "?spm=a2g0o.detail.search.0"));

        [Test]
        public void GivenAltexKeyword_WhenGettingSearchUrl_ThenReturnsAltexUrl()
            => Assert.That(
                searchService.GetSearchUrl("altex laptop", "auto"),
                Is.EqualTo("https://altex.ro/cauta/?q=laptop"));

        [Test]
        public void GivenAnimaxKeyword_WhenGettingSearchUrl_ThenReturnsAnimaxUrl()
            => Assert.That(
                searchService.GetSearchUrl("animax test 1", "auto"),
                Is.EqualTo("https://animax.ro/search?q=test+1"));

        [Test]
        public void GivenAppstoreKeyword_WhenGettingSearchUrl_ThenReturnsAppStoreUrl()
            => Assert.That(
                searchService.GetSearchUrl("appstore spotify", "auto"),
                Is.EqualTo("https://apple.com/uk/search/spotify?src=globalnav"));

        [Test]
        public void GivenArchWikiKeyword_WhenGettingSearchUrl_ThenReturnsArchWikiUrl()
            => Assert.That(
                searchService.GetSearchUrl("arch wiki bluetooth", "auto"),
                Is.EqualTo("https://wiki.archlinux.org/index.php?search=bluetooth"));

        [Test]
        public void GivenAuchanKeyword_WhenGettingSearchUrl_ThenReturnsAuchanUrl()
            => Assert.That(
                searchService.GetSearchUrl("auchan lapte", "auto"),
                Is.EqualTo("https://auchan.ro/lapte"));

        [Test]
        public void GivenAudibleKeyword_WhenGettingSearchUrl_ThenReturnsAudibleUrl()
            => Assert.That(
                searchService.GetSearchUrl("audible dune", "auto"),
                Is.EqualTo("https://audible.com/search?advsearchKeywords=dune"));

        [Test]
        public void GivenCarturestiKeyword_WhenGettingSearchUrl_ThenReturnsCarturestiUrl()
            => Assert.That(
                searchService.GetSearchUrl("carturesti dune", "auto"),
                Is.EqualTo("https://carturesti.ro/product/search/dune"));

        [Test]
        public void GivenCarturestiKeywordWithDiacritics_WhenGettingSearchUrl_ThenReturnsCarturestiUrl()
            => Assert.That(
                searchService.GetSearchUrl("Cărturești lord\u00A0of\u00A0the\u00A0rings", "auto"),
                Is.EqualTo(
                    "https://carturesti.ro/product/search/lord%20of%20the%20rings"));

        [Test]
        public void GivenDecathlonKeyword_WhenGettingSearchUrl_ThenReturnsDecathlonUrl()
            => Assert.That(
                searchService.GetSearchUrl("decathlon bike", "auto"),
                Is.EqualTo("https://decathlon.ro/search?Ntt=bike"));

        [Test]
        public void GivenDedemanKeyword_WhenGettingSearchUrl_ThenReturnsDedemanUrl()
            => Assert.That(
                searchService.GetSearchUrl("dedeman vopsea", "auto"),
                Is.EqualTo("https://dedeman.ro/ro/catalogsearch/result/v2?q=vopsea"));

        [Test]
        public void GivenDexKeyword_WhenGettingSearchUrl_ThenReturnsDexOnlineUrl()
            => Assert.That(
                searchService.GetSearchUrl("dex pisica", "auto"),
                Is.EqualTo("https://dexonline.ro/definitie/pisica"));

        [Test]
        public void GivenDigi24Keyword_WhenGettingSearchUrl_ThenReturnsDigi24Url()
            => Assert.That(
                searchService.GetSearchUrl("digi24 alegeri", "auto"),
                Is.EqualTo("https://digi24.ro/cautare?q=alegeri"));

        [Test]
        public void GivenEbayKeyword_WhenGettingSearchUrl_ThenReturnsEbayUrl()
            => Assert.That(
                searchService.GetSearchUrl("ebay laptop", "auto"),
                Is.EqualTo("https://ebay.com/sch/i.html?_nkw=laptop"));

        [Test]
        public void GivenEmagKeyword_WhenGettingSearchUrl_ThenReturnsEmagUrl()
            => Assert.That(
                searchService.GetSearchUrl("emag laptop", "auto"),
                Is.EqualTo("https://emag.ro/search/laptop"));

        [Test]
        public void GivenEvomagKeyword_WhenGettingSearchUrl_ThenReturnsEvomagUrl()
            => Assert.That(
                searchService.GetSearchUrl("evomag ssd", "auto"),
                Is.EqualTo("https://evomag.ro/?sn.q=ssd"));

        [Test]
        public void GivenFacebookKeyword_WhenGettingSearchUrl_ThenReturnsTextSearchWithFacebookSite()
            => Assert.That(
                searchService.GetSearchUrl("facebook cats", "auto"),
                Does.Contain("site%3Afacebook.com%20cats"));

        [Test]
        public void GivenFdroidKeyword_WhenGettingSearchUrl_ThenReturnsFdroidUrl()
            => Assert.That(
                searchService.GetSearchUrl("fdroid vlc", "auto"),
                Is.EqualTo("https://search.f-droid.org/?q=vlc"));

        [Test]
        public void GivenFDroidHyphenatedKeyword_WhenGettingSearchUrl_ThenReturnsFdroidUrl()
            => Assert.That(
                searchService.GetSearchUrl("f-droid vlc", "auto"),
                Is.EqualTo("https://search.f-droid.org/?q=vlc"));

        [Test]
        [SetUICulture("en-GB")]
        public void GivenFirefoxExtensionKeyword_WhenGettingSearchUrl_ThenReturnsFirefoxExtensionsEnGbUrl()
            => Assert.That(
                searchService.GetSearchUrl("firefox extension ublock", "auto"),
                Is.EqualTo("https://addons.mozilla.org/en-GB/firefox/search/?q=ublock"));

        [Test]
        [SetUICulture("ro-RO")]
        public void GivenFirefoxExtensionKeyword_WhenGettingSearchUrl_ThenReturnsFirefoxExtensionsRoUrl()
            => Assert.That(
                searchService.GetSearchUrl("firefox extension ublock", "auto"),
                Is.EqualTo("https://addons.mozilla.org/ro/firefox/search/?q=ublock"));

        [Test]
        public void GivenFlancoKeyword_WhenGettingSearchUrl_ThenReturnsFlancoUrl()
            => Assert.That(
                searchService.GetSearchUrl("flanco tv", "auto"),
                Is.EqualTo("https://flanco.ro/catalogsearch/result/?q=tv"));

        [Test]
        public void GivenFlathubKeyword_WhenGettingSearchUrl_ThenReturnsFlathubUrl()
            => Assert.That(
                searchService.GetSearchUrl("flathub vlc", "auto"),
                Is.EqualTo("https://flathub.org/apps/search/vlc"));

        [Test]
        public void GivenFlipRoKeyword_WhenGettingSearchUrl_ThenReturnsFlipRoUrl()
            => Assert.That(
                searchService.GetSearchUrl("flip.ro laptop", "auto"),
                Is.EqualTo("https://flip.ro/magazin/?search=laptop"));

        [Test]
        public void GivenG2aKeyword_WhenGettingSearchUrl_ThenReturnsG2aUrl()
            => Assert.That(
                searchService.GetSearchUrl("g2a cyberpunk", "auto"),
                Is.EqualTo("https://g2a.com/search?query=cyberpunk"));

        [Test]
        public void GivenGitHubKeyword_WhenGettingSearchUrl_ThenReturnsTextSearchWithGitHubSite()
            => Assert.That(
                searchService.GetSearchUrl("github dotnet runtime", "auto"),
                Does.Contain("site%3Agithub.com%20dotnet%20runtime"));

        [Test]
        public void GivenGogKeyword_WhenGettingSearchUrl_ThenReturnsGogUrl()
            => Assert.That(
                searchService.GetSearchUrl("gog witcher", "auto"),
                Is.EqualTo("https://gog.com/en/games?query=witcher"));

        [Test]
        public void GivenHornbachKeyword_WhenGettingSearchUrl_ThenReturnsHornbachUrl()
            => Assert.That(
                searchService.GetSearchUrl("hornbach vopsea", "auto"),
                Is.EqualTo("https://hornbach.ro/s/vopsea"));

        [Test]
        [SetUICulture("ro-RO")]
        public void GivenIkeaKeyword_WhenGettingSearchUrl_ThenReturnsIkeaRoUrl()
            => Assert.That(
                searchService.GetSearchUrl("ikea scaun", "auto"),
                Is.EqualTo("https://ikea.com/ro/ro/search/?q=scaun"));

        [Test]
        [SetUICulture("en-GB")]
        public void GivenIkeaKeyword_WhenGettingSearchUrl_ThenReturnsIkeaGbUrl()
            => Assert.That(
                searchService.GetSearchUrl("ikea chair", "auto"),
                Is.EqualTo("https://ikea.com/gb/en/search/?q=chair"));

        [Test]
        public void GivenImdbKeyword_WhenGettingSearchUrl_ThenReturnsImdbUrl()
            => Assert.That(
                searchService.GetSearchUrl("imdb inception", "auto"),
                Is.EqualTo("https://libremdb.iket.me/find?q=inception"));

        [Test]
        public void GivenInstagramKeyword_WhenGettingSearchUrl_ThenReturnsInstagramUrl()
            => Assert.That(
                searchService.GetSearchUrl("instagram cats", "auto"),
                Is.EqualTo("https://instagram.com/popular/cats"));

        [Test]
        public void GivenJyskKeyword_WhenGettingSearchUrl_ThenReturnsJyskUrl()
            => Assert.That(
                searchService.GetSearchUrl("jysk scaun", "auto"),
                Is.EqualTo("https://jysk.ro/search?query=scaun"));

        [Test]
        public void GivenLeroyMerlinKeyword_WhenGettingSearchUrl_ThenReturnsLeroyMerlinUrl()
            => Assert.That(
                searchService.GetSearchUrl("leroy merlin vopsea", "auto"),
                Is.EqualTo("https://leroymerlin.ro/produse/search/vopsea"));

        [Test]
        public void GivenLidlKeyword_WhenGettingSearchUrl_ThenReturnsLidlUrl()
            => Assert.That(
                searchService.GetSearchUrl("lidl cafea", "auto"),
                Is.EqualTo("https://lidl.ro/q/search?q=cafea"));

        [Test]
        public void GivenLinkedinKeyword_WhenGettingSearchUrl_ThenReturnsLinkedinUrl()
            => Assert.That(
                searchService.GetSearchUrl("linkedin developer", "auto"),
                Is.EqualTo("https://linkedin.com/search/results/all/?keywords=developer"));

        [Test]
        public void GivenModDbKeyword_WhenGettingSearchUrl_ThenReturnsModDbUrl()
            => Assert.That(
                searchService.GetSearchUrl("moddb half-life", "auto"),
                Is.EqualTo("https://moddb.com/search?q=half-life"));

        [TestCase("mömax test 2")]
        [TestCase("momax test 2")]
        [TestCase("moemax test 2")]
        public void GivenMoemaxKeyword_WhenGettingSearchUrl_ThenReturnsMoemaxUrl(string query)
            => Assert.That(
                searchService.GetSearchUrl(query, "auto"),
                Is.EqualTo("https://moemax.ro/s/?s=test%202"));

        [Test]
        public void GivenMcWikiKeyword_WhenGettingSearchUrl_ThenReturnsMinecraftWikiUrl()
            => Assert.That(
                searchService.GetSearchUrl("mc wiki creeper", "auto"),
                Is.EqualTo("https://minecraft.wiki/?search=creeper"));

        [Test]
        public void GivenMinecraftWikiKeyword_WhenGettingSearchUrl_ThenReturnsMinecraftWikiUrl()
            => Assert.That(
                searchService.GetSearchUrl("minecraft wiki creeper", "auto"),
                Is.EqualTo("https://minecraft.wiki/?search=creeper"));

        [Test]
        public void GivenMcHeadKeyword_WhenGettingSearchUrl_ThenReturnsMinecraftHeadsUrl()
            => Assert.That(
                searchService.GetSearchUrl("mc head dragon", "auto"),
                Is.EqualTo(
                    "https://minecraft-heads.com/custom-heads/search?searchterm=dragon"));

        [Test]
        public void GivenMinecraftHeadKeyword_WhenGettingSearchUrl_ThenReturnsMinecraftHeadsUrl()
            => Assert.That(
                searchService.GetSearchUrl("minecraft head dragon", "auto"),
                Is.EqualTo(
                    "https://minecraft-heads.com/custom-heads/search?searchterm=dragon"));

        [Test]
        public void GivenMcSchematicKeyword_WhenGettingSearchUrl_ThenReturnsPlanetMinecraftSchematicsUrl()
            => Assert.That(
                searchService.GetSearchUrl("mc schematic castle", "auto"),
                Is.EqualTo("https://planetminecraft.com/projects/?keywords=castle"));

        [Test]
        public void GivenMinecraftSchematicKeyword_WhenGettingSearchUrl_ThenReturnsPlanetMinecraftSchematicsUrl()
            => Assert.That(
                searchService.GetSearchUrl("minecraft schematic castle", "auto"),
                Is.EqualTo("https://planetminecraft.com/projects/?keywords=castle"));

        [Test]
        public void GivenNameMcKeyword_WhenGettingSearchUrl_ThenReturnsNameMcUrl()
            => Assert.That(
                searchService.GetSearchUrl("namemc Notch", "auto"),
                Is.EqualTo("https://namemc.com/search?q=Notch"));

        [Test]
        public void GivenNetflixKeyword_WhenGettingSearchUrl_ThenReturnsNetflixUrl()
            => Assert.That(
                searchService.GetSearchUrl("netflix stranger things", "auto"),
                Is.EqualTo("https://netflix.com/search?q=stranger%20things"));

        [Test]
        public void GivenNexusModsKeyword_WhenGettingSearchUrl_ThenReturnsNexusModsUrl()
            => Assert.That(
                searchService.GetSearchUrl("nexusmods skyrim", "auto"),
                Is.EqualTo("https://nexusmods.com/search?keyword=skyrim"));

        [Test]
        public void GivenNuGetKeyword_WhenGettingSearchUrl_ThenReturnsNuGetUrl()
            => Assert.That(
                searchService.GetSearchUrl("nuget nuciapi middleware", "auto"),
                Is.EqualTo("https://nuget.org/packages?q=nuciapi%20middleware"));

        [Test]
        public void GivenOdyseeKeyword_WhenGettingSearchUrl_ThenReturnsOdyseeUrl()
            => Assert.That(
                searchService.GetSearchUrl("odysee cooking", "auto"),
                Is.EqualTo("https://odysee.com/$/search?q=cooking"));

        [Test]
        public void GivenOlxKeyword_WhenGettingSearchUrl_ThenReturnsOlxUrl()
            => Assert.That(
                searchService.GetSearchUrl("olx laptop", "auto"),
                Is.EqualTo("https://olx.ro/d/oferte/q-laptop"));

        [Test]
        public void GivenPcGarageKeyword_WhenGettingSearchUrl_ThenReturnsPcGarageUrl()
            => Assert.That(
                searchService.GetSearchUrl("pcgarage ssd", "auto"),
                Is.EqualTo("https://pcgarage.ro/cauta/ssd"));

        [Test]
        public void GivenPinterestKeyword_WhenGettingSearchUrl_ThenReturnsPinterestUrl()
            => Assert.That(
                searchService.GetSearchUrl("pinterest cats", "auto"),
                Is.EqualTo("https://pinterest.com/search/pins/?q=cats"));

        [Test]
        public void GivenPlanetMinecraftKeyword_WhenGettingSearchUrl_ThenReturnsPlanetMinecraftUrl()
            => Assert.That(
                searchService.GetSearchUrl("planet minecraft castle", "auto"),
                Is.EqualTo("https://planetminecraft.com/resources/?keywords=castle"));

        [Test]
        public void GivenPlayStoreKeyword_WhenGettingSearchUrl_ThenReturnsPlayStoreUrl()
            => Assert.That(
                searchService.GetSearchUrl("play store spotify", "auto"),
                Is.EqualTo("https://play.google.com/store/search?q=spotify"));

        [Test]
        public void GivenPlaystoreKeyword_WhenGettingSearchUrl_ThenReturnsPlayStoreUrl()
            => Assert.That(
                searchService.GetSearchUrl("playstore spotify", "auto"),
                Is.EqualTo("https://play.google.com/store/search?q=spotify"));

        [Test]
        public void GivenPlexKeyword_WhenGettingSearchUrl_ThenReturnsPlexUrl()
            => Assert.That(
                searchService.GetSearchUrl("plex inception", "auto"),
                Is.EqualTo(
                    "https://app.plex.tv/desktop/#!/search?pivot=top&query=inception"));

        [Test]
        public void GivenProtonDbKeyword_WhenGettingSearchUrl_ThenReturnsProtonDbUrl()
            => Assert.That(
                searchService.GetSearchUrl("protondb cyberpunk", "auto"),
                Is.EqualTo("https://protondb.com/search?q=cyberpunk"));

        [Test]
        public void GivenRedditKeyword_WhenGettingSearchUrl_ThenReturnsRedlibUrl()
            => Assert.That(
                searchService.GetSearchUrl("reddit cats", "auto"),
                Does.Contain("search?q=cats"));

        [Test]
        public void GivenRtingsKeyword_WhenGettingSearchUrl_ThenReturnsRtingsUrl()
            => Assert.That(
                searchService.GetSearchUrl("rtings tv", "auto"),
                Is.EqualTo("https://rtings.com/search?q=tv"));

        [Test]
        public void GivenSinsayKeyword_WhenGettingSearchUrl_ThenReturnsSinsayUrl()
            => Assert.That(
                searchService.GetSearchUrl("sinsay dress", "auto"),
                Is.EqualTo("https://sinsay.com/ro/ro/?query=dress"));

        [Test]
        public void GivenSpigotKeyword_WhenGettingSearchUrl_ThenReturnsSpigotUrl()
            => Assert.That(
                searchService.GetSearchUrl("spigot worldedit", "auto"),
                Is.EqualTo(
                    "https://spigotmc.org/search/294718421/?q=worldedit&o=relevance"));

        [Test]
        public void GivenSpyshopKeyword_WhenGettingSearchUrl_ThenReturnsSpyShopUrl()
            => Assert.That(
                searchService.GetSearchUrl("spyshop camera", "auto"),
                Is.EqualTo(
                    "https://spy-shop.ro/catalogsearch/result/?q=camera&o=relevance"));

        [Test]
        public void GivenSpyShopHyphenatedKeyword_WhenGettingSearchUrl_ThenReturnsSpyShopUrl()
            => Assert.That(
                searchService.GetSearchUrl("spy-shop camera", "auto"),
                Is.EqualTo(
                    "https://spy-shop.ro/catalogsearch/result/?q=camera&o=relevance"));

        [Test]
        public void GivenSteamDbKeyword_WhenGettingSearchUrl_ThenReturnsSteamDbUrl()
            => Assert.That(
                searchService.GetSearchUrl("steamdb half-life", "auto"),
                Is.EqualTo("https://steamdb.info/search/?a=all&q=half-life"));

        [Test]
        public void GivenTripadvisorKeyword_WhenGettingSearchUrl_ThenReturnsTripadvisorUrl()
            => Assert.That(
                searchService.GetSearchUrl("tripadvisor paris", "auto"),
                Is.EqualTo("https://tripadvisor.com/Search?q=paris"));

        [Test]
        public void GivenTvDbKeyword_WhenGettingSearchUrl_ThenReturnsTvDbUrl()
            => Assert.That(
                searchService.GetSearchUrl("tvdb breaking bad", "auto"),
                Is.EqualTo("https://thetvdb.com/search?query=breaking%20bad"));

        [Test]
        public void GivenTheTvDbKeyword_WhenGettingSearchUrl_ThenReturnsTvDbUrl()
            => Assert.That(
                searchService.GetSearchUrl("thetvdb breaking bad", "auto"),
                Is.EqualTo("https://thetvdb.com/search?query=breaking%20bad"));

        [Test]
        public void GivenUespKeyword_WhenGettingSearchUrl_ThenReturnsUespUrl()
            => Assert.That(
                searchService.GetSearchUrl("uesp dragonborn", "auto"),
                Is.EqualTo("https://en.uesp.net/wiki/Special:Search?search=dragonborn"));

        [Test]
        public void GivenSkyrimWikiKeyword_WhenGettingSearchUrl_ThenReturnsUespUrl()
            => Assert.That(
                searchService.GetSearchUrl("skyrim wiki dragonborn", "auto"),
                Is.EqualTo("https://en.uesp.net/wiki/Special:Search?search=dragonborn"));

        [Test]
        public void GivenEsoWikiKeyword_WhenGettingSearchUrl_ThenReturnsUespUrl()
            => Assert.That(
                searchService.GetSearchUrl("eso wiki lorebook", "auto"),
                Is.EqualTo("https://en.uesp.net/wiki/Special:Search?search=lorebook"));

        [Test]
        public void GivenElderScrollsWikiKeyword_WhenGettingSearchUrl_ThenReturnsUespUrl()
            => Assert.That(
                searchService.GetSearchUrl("elder scrolls wiki dwemer", "auto"),
                Is.EqualTo("https://en.uesp.net/wiki/Special:Search?search=dwemer"));

        [Test]
        public void GivenVintedKeyword_WhenGettingSearchUrl_ThenReturnsVintedUrl()
            => Assert.That(
                searchService.GetSearchUrl("vinted jacket", "auto"),
                Is.EqualTo("https://vinted.com/catalog?search_text=jacket"));

        [Test]
        public void GivenWikipediaKeyword_WhenGettingSearchUrl_ThenReturnsWikipediaInstanceUrl()
            => Assert.That(
                searchService.GetSearchUrl("wikipedia cats", "auto"),
                Does.Contain("wikipedia.org").Or.Contain("wikiless"));

        [Test]
        [SetUICulture("ro-RO")]
        public void GivenWikipediaKeywordAndRoRoCulture_WhenGettingSearchUrl_ThenReturnsRomanianWikipediaUrl()
            => Assert.That(
                searchService.GetSearchUrl("wikipedia pisica", "auto"),
                Does.Contain("ro.wikipedia.org").Or.Contain("wikiless"));

        [Test]
        [SetUICulture("en-GB")]
        public void GivenWikipediaKeywordAndEnGbCulture_WhenGettingSearchUrl_ThenReturnsEnglishWikipediaUrl()
            => Assert.That(
                searchService.GetSearchUrl("wikipedia cats", "auto"),
                Does.Contain("en.wikipedia.org").Or.Contain("wikiless"));

        [Test]
        public void GivenYoutubeKeyword_WhenGettingSearchUrl_ThenReturnsYewtubeUrl()
            => Assert.That(
                searchService.GetSearchUrl("youtube cats", "auto"),
                Is.EqualTo("https://yewtu.be/search?q=cats"));

        [Test]
        public void GivenBoobpediaKeyword_WhenGettingSearchUrl_ThenReturnsBoobpediaUrl()
            => Assert.That(
                searchService.GetSearchUrl("boobpedia elodia", "auto"),
                Is.EqualTo(
                    "https://boobpedia.com/wiki/index.php?title=Special%3ASearch"
                    + "&search=elodia&go=Go"));

        [Test]
        public void GivenMicroWikiKeyword_WhenGettingSearchUrl_ThenReturnsMicroWikiUrl()
            => Assert.That(
                searchService.GetSearchUrl("microwiki Nucilandia", "auto"),
                Is.EqualTo(
                    "https://micronations.wiki/index.php?search=Nucilandia"
                    + "&title=Special%3ASearch&go=Go"));

        [Test]
        public void GivenUppercaseMicroWikiKeyword_WhenGettingSearchUrl_ThenReturnsMicroWikiUrl()
            => Assert.That(
                searchService.GetSearchUrl("MICROWIKI Nucilandia", "auto"),
                Is.EqualTo(
                    "https://micronations.wiki/index.php?search=Nucilandia"
                    + "&title=Special%3ASearch&go=Go"));

        [Test]
        public void GivenMicroWikiKeywordWithMultipleWords_WhenGettingSearchUrl_ThenEscapesTheQuery()
            => Assert.That(
                searchService.GetSearchUrl("microwiki Roman Empire", "auto"),
                Is.EqualTo(
                    "https://micronations.wiki/index.php?search=Roman%20Empire"
                    + "&title=Special%3ASearch&go=Go"));

        [Test]
        [SetUICulture("en-GB")]
        public void GivenFirefoxExtensionsPluralKeyword_WhenGettingSearchUrl_ThenReturnsFirefoxExtensionsUrl()
            => Assert.That(
                searchService.GetSearchUrl("firefox extensions ublock", "auto"),
                Is.EqualTo("https://addons.mozilla.org/en-GB/firefox/search/?q=ublock"));

        [Test]
        public void GivenMcHeadsPluralKeyword_WhenGettingSearchUrl_ThenReturnsMinecraftHeadsUrl()
            => Assert.That(
                searchService.GetSearchUrl("mc heads dragon", "auto"),
                Is.EqualTo(
                    "https://minecraft-heads.com/custom-heads/search?searchterm=dragon"));

        [Test]
        public void GivenMinecraftHeadsPluralKeyword_WhenGettingSearchUrl_ThenReturnsMinecraftHeadsUrl()
            => Assert.That(
                searchService.GetSearchUrl("minecraft heads dragon", "auto"),
                Is.EqualTo(
                    "https://minecraft-heads.com/custom-heads/search?searchterm=dragon"));

        [Test]
        public void GivenMcSchematicsPluralKeyword_WhenGettingSearchUrl_ThenReturnsPlanetMinecraftSchematicsUrl()
            => Assert.That(
                searchService.GetSearchUrl("mc schematics castle", "auto"),
                Is.EqualTo("https://planetminecraft.com/projects/?keywords=castle"));

        [Test]
        public void GivenMinecraftSchematicsPluralKeyword_WhenGettingSearchUrl_ThenReturnsPlanetMinecraftSchematicsUrl()
            => Assert.That(
                searchService.GetSearchUrl("minecraft schematics castle", "auto"),
                Is.EqualTo("https://planetminecraft.com/projects/?keywords=castle"));

        [Test]
        public void GivenMorrowindWikiKeyword_WhenGettingSearchUrl_ThenReturnsUespUrl()
            => Assert.That(
                searchService.GetSearchUrl("morrowind wiki dunmer", "auto"),
                Is.EqualTo("https://en.uesp.net/wiki/Special:Search?search=dunmer"));

        [Test]
        public void GivenOblivionWikiKeyword_WhenGettingSearchUrl_ThenReturnsUespUrl()
            => Assert.That(
                searchService.GetSearchUrl("oblivion wiki daedra", "auto"),
                Is.EqualTo("https://en.uesp.net/wiki/Special:Search?search=daedra"));

        [Test]
        public void GivenTesWikiKeyword_WhenGettingSearchUrl_ThenReturnsUespUrl()
            => Assert.That(
                searchService.GetSearchUrl("tes wiki shouts", "auto"),
                Is.EqualTo("https://en.uesp.net/wiki/Special:Search?search=shouts"));

        [Test]
        public void GivenSpyShopRoKeyword_WhenGettingSearchUrl_ThenReturnsSpyShopUrl()
            => Assert.That(
                searchService.GetSearchUrl("spy-shop.ro camera", "auto"),
                Is.EqualTo(
                    "https://spy-shop.ro/catalogsearch/result/?q=camera&o=relevance"));

        [Test]
        public void GivenSpyshopRoKeyword_WhenGettingSearchUrl_ThenReturnsSpyShopUrl()
            => Assert.That(
                searchService.GetSearchUrl("spyshop.ro camera", "auto"),
                Is.EqualTo(
                    "https://spy-shop.ro/catalogsearch/result/?q=camera&o=relevance"));

        // ── Domain blacklists ─────────────────────────────────────────────────

        [Test]
        public void GivenMinecraftQuery_WhenGettingTextSearchUrl_ThenIncludesFandomBlacklist()
            => Assert.That(
                searchService.GetSearchUrl("minecraft building", "text"),
                Does.Contain("fandom"));

        [Test]
        public void GivenTerrariaQuery_WhenGettingTextSearchUrl_ThenIncludesArcenservFandomAndNeoseekerBlacklists()
            => Assert.That(
                searchService.GetSearchUrl("terraria boss", "text"),
                Does.Contain("arcenserv").And.Contain("fandom").And.Contain("neoseeker"));

        [Test]
        public void GivenBg3Query_WhenGettingTextSearchUrl_ThenIncludesFextralifeBlacklist()
            => Assert.That(
                searchService.GetSearchUrl("bg3 build", "text"),
                Does.Contain("fextralife"));

        [Test]
        public void GivenBg3Query_WhenGettingTextSearchUrl_ThenIncludesFandomBlacklist()
            => Assert.That(
                searchService.GetSearchUrl("bg3 build", "text"),
                Does.Contain("fandom"));

        [Test]
        public void GivenBorderlandsQuery_WhenGettingTextSearchUrl_ThenIncludesFextralifeBlacklist()
            => Assert.That(
                searchService.GetSearchUrl("borderlands guns", "text"),
                Does.Contain("fextralife"));

        [Test]
        public void GivenBorderlandsQuery_WhenGettingTextSearchUrl_ThenIncludesHuijiwikiBlacklist()
            => Assert.That(
                searchService.GetSearchUrl("borderlands guns", "text"),
                Does.Contain("huijiwiki"));

        [Test]
        public void GivenOsrsQuery_WhenGettingTextSearchUrl_ThenIncludesFandomBlacklist()
            => Assert.That(
                searchService.GetSearchUrl("osrs quest guide", "text"),
                Does.Contain("fandom"));

        [Test]
        public void GivenOsrsQuery_WhenGettingTextSearchUrl_ThenIncludesNeoseekerBlacklist()
            => Assert.That(
                searchService.GetSearchUrl("osrs quest guide", "text"),
                Does.Contain("neoseeker"));

        [Test]
        public void GivenOsrsQuery_WhenGettingTextSearchUrl_ThenIncludesStrategywikiBlacklist()
            => Assert.That(
                searchService.GetSearchUrl("osrs quest guide", "text"),
                Does.Contain("strategywiki"));

        [Test]
        public void GivenFactorioQuery_WhenGettingTextSearchUrl_ThenIncludesFandomBlacklist()
            => Assert.That(
                searchService.GetSearchUrl("factorio base design", "text"),
                Does.Contain("fandom"));

        [Test]
        public void GivenWarhammerQuery_WhenGettingTextSearchUrl_ThenIncludesFandomBlacklist()
            => Assert.That(
                searchService.GetSearchUrl("warhammer lore", "text"),
                Does.Contain("fandom"));

        [Test]
        public void GivenWh40kQuery_WhenGettingTextSearchUrl_ThenIncludesFandomBlacklist()
            => Assert.That(
                searchService.GetSearchUrl("wh40k space marine", "text"),
                Does.Contain("fandom"));

        [Test]
        public void Given40kQuery_WhenGettingTextSearchUrl_ThenIncludesFandomBlacklist()
            => Assert.That(
                searchService.GetSearchUrl("40k tau build", "text"),
                Does.Contain("fandom"));

        [Test]
        public void GivenStellarisQuery_WhenGettingTextSearchUrl_ThenIncludesStellarisFandomBlacklist()
            => Assert.That(
                searchService.GetSearchUrl("stellaris", "text"),
                Does.Contain("stellaris.fandom.com"));

        [Test]
        public void GivenStellarisQuery_WhenGettingAutoSearchUrl_ThenIncludesStellarisFandomBlacklist()
            => Assert.That(
                searchService.GetSearchUrl("stellaris", "auto"),
                Does.Contain("stellaris.fandom.com"));

        [Test]
        public void GivenHoi4Query_WhenGettingTextSearchUrl_ThenIncludesHeartsOfIronFandomBlacklist()
            => Assert.That(
                searchService.GetSearchUrl("hoi4 template", "text"),
                Does.Contain("heartsofiron.fandom.com"));

        [Test]
        public void GivenHeartsOfIron4Query_WhenGettingTextSearchUrl_ThenIncludesHeartsOfIronFandomBlacklist()
            => Assert.That(
                searchService.GetSearchUrl("hearts of iron 4 italy guide", "text"),
                Does.Contain("heartsofiron.fandom.com"));

        [Test]
        public void GivenHeartsOfIronIvQuery_WhenGettingAutoSearchUrl_ThenIncludesHeartsOfIronFandomBlacklist()
            => Assert.That(
                searchService.GetSearchUrl("hearts of iron iv navy guide", "auto"),
                Does.Contain("heartsofiron.fandom.com"));

        [Test]
        public void GivenSkyrimQuery_WhenGettingTextSearchUrl_ThenIncludesFextralifeBlacklist()
            => Assert.That(
                searchService.GetSearchUrl("skyrim archery build", "text"),
                Does.Contain("fextralife"));

        [Test]
        public void GivenSkyrimQuery_WhenGettingTextSearchUrl_ThenIncludesFandomBlacklist()
            => Assert.That(
                searchService.GetSearchUrl("skyrim archery build", "text"),
                Does.Contain("fandom"));

        [Test]
        public void GivenBaldurQuery_WhenGettingTextSearchUrl_ThenIncludesFextralifeBlacklist()
            => Assert.That(
                searchService.GetSearchUrl("baldur paladin guide", "text"),
                Does.Contain("fextralife"));

        [Test]
        public void GivenBaldurQuery_WhenGettingTextSearchUrl_ThenIncludesFandomBlacklist()
            => Assert.That(
                searchService.GetSearchUrl("baldur paladin guide", "text"),
                Does.Contain("fandom"));

        [Test]
        public void GivenGtaQuery_WhenGettingTextSearchUrl_ThenIncludesRequestedDomainBlacklists()
            => Assert.That(
                searchService.GetSearchUrl("gta mission guide", "text"),
                Does.Contain("grandtheftwiki.com")
                    .And.Contain("gta.fandom.com")
                    .And.Contain("wikigta.org")
                    .And.Contain("gtastarsandstripes.miraheze.org")
                    .And.Contain("neoseeker.com")
                    .And.Contain("rockstargames.fandom.com")
                    .And.Contain("gtaboom.com")
                    .And.Contain("sportskeeda.com")
                    .And.Contain("gta5wiki.com"));

        [Test]
        public void GivenGrandTheftAutoQuery_WhenGettingTextSearchUrl_ThenIncludesGtaBlacklist()
            => Assert.That(
                searchService.GetSearchUrl("grand theft auto cheats", "text"),
                Does.Contain("grandtheftwiki.com"));

        [Test]
        public void GivenKcdQuery_WhenGettingTextSearchUrl_ThenIncludesRequestedDomainBlacklists()
            => Assert.That(
                searchService.GetSearchUrl("kcd quest guide", "text"),
                Does.Contain("kingdom-come-deliverance.fandom.com")
                    .And.Contain("kingdomcomedeliverance.wiki.fextralife.com")
                    .And.Contain("kingdom-come-deliverance.vidyawiki.com"));

        [Test]
        public void GivenKingdomComeDeliveranceIiQuery_WhenGettingTextSearchUrl_ThenIncludesKcdBlacklist()
            => Assert.That(
                searchService.GetSearchUrl("kingdom come deliverance ii build", "text"),
                Does.Contain("kingdom-come-deliverance.fandom.com"));

        [Test]
        public void GivenKingdomComeColonDeliverance2Query_WhenGettingTextSearchUrl_ThenIncludesKcdBlacklist()
            => Assert.That(
                searchService.GetSearchUrl("kingdom come: deliverance 2 map", "text"),
                Does.Contain("kingdomcomedeliverance.wiki.fextralife.com"));

        [Test]
        public void GivenAsoiafWikiQuery_WhenGettingTextSearchUrl_ThenIncludesRequestedDomainBlacklists()
            => Assert.That(
                searchService.GetSearchUrl("asoiaf wiki targaryen", "text"),
                Does.Contain("wikiofthrones.com")
                    .And.Contain("gameofthrones.fandom.com")
                    .And.Contain("hbo-tv.fandom.com")
                    .And.Contain("listofdeaths.fandom.com")
                    .And.Contain("hieloyfuego.fandom.com"));

        [Test]
        public void GivenSongOfIceAndFireWikiQuery_WhenGettingTextSearchUrl_ThenIncludesRequestedDomainBlacklists()
            => Assert.That(
                searchService.GetSearchUrl("a song of ice and fire wiki stark", "text"),
                Does.Contain("wikiofthrones.com")
                    .And.Contain("gameofthrones.fandom.com")
                    .And.Contain("hbo-tv.fandom.com")
                    .And.Contain("listofdeaths.fandom.com")
                    .And.Contain("hieloyfuego.fandom.com"));

        [Test]
        public void GivenGameOfThronesWikiQuery_WhenGettingTextSearchUrl_ThenIncludesRequestedDomainBlacklists()
            => Assert.That(
                searchService.GetSearchUrl("game of thrones wiki jon snow", "text"),
                Does.Contain("wikiofthrones.com")
                    .And.Contain("gameofthrones.fandom.com")
                    .And.Contain("hbo-tv.fandom.com")
                    .And.Contain("listofdeaths.fandom.com")
                    .And.Contain("hieloyfuego.fandom.com"));

        [Test]
        public void GivenHouseOfTheDragonWikiQuery_WhenGettingTextSearchUrl_ThenIncludesRequestedDomainBlacklists()
            => Assert.That(
                searchService.GetSearchUrl("house of the dragon wiki daemon", "text"),
                Does.Contain("wikiofthrones.com")
                    .And.Contain("gameofthrones.fandom.com")
                    .And.Contain("hbo-tv.fandom.com")
                    .And.Contain("listofdeaths.fandom.com")
                    .And.Contain("hieloyfuego.fandom.com"));

        // ── Deobfuscation ─────────────────────────────────────────────────────

        [Test]
        public void GivenObfuscatedQuery_WhenGettingSearchUrl_ThenDeobfuscatesBeforeSearching()
        {
            INuciTextObfuscator obfuscator = new NuciTextObfuscator(123456789);
            NuciTextObfuscatorOptions options = new() { UseApproximateReplacements = true };
            string obfuscatedQuery = obfuscator.Obfuscate("cats", options);

            string result = searchService.GetSearchUrl(obfuscatedQuery, "auto");

            Assert.That(
                result,
                Does.StartWith("https://search.brave.com/search?q=")
                    .Or.StartWith("https://duckduckgo.com/?q="));
        }

        [Test]
        public void GivenObfuscatedKeywordQuery_WhenGettingSearchUrl_ThenDeobfuscatesAndRedirects()
        {
            INuciTextObfuscator obfuscator = new NuciTextObfuscator(123456789);
            NuciTextObfuscatorOptions options = new() { UseApproximateReplacements = true };
            string obfuscatedQuery = obfuscator.Obfuscate("emag laptop", options);

            string result = searchService.GetSearchUrl(obfuscatedQuery, "auto");

            Assert.That(result, Is.EqualTo("https://emag.ro/search/laptop"));
        }

        [Test]
        public void GivenObfuscatedIpAddressQuery_WhenGettingSearchUrl_ThenDeobfuscatesAndMatchesPattern()
        {
            INuciTextObfuscator obfuscator = new NuciTextObfuscator(123456789);
            NuciTextObfuscatorOptions options = new() { UseApproximateReplacements = true };
            string obfuscatedQuery = obfuscator.Obfuscate("my ip address", options);

            string result = searchService.GetSearchUrl(obfuscatedQuery, "auto");

            Assert.That(result, Is.EqualTo("https://duckduckgo.com/?q=my%20ip%20address"));
        }

        [Test]
        public void GivenObfuscatedQueryWithSearchType_WhenGettingSearchUrl_ThenDeobfuscatesQueryOnly()
        {
            INuciTextObfuscator obfuscator = new NuciTextObfuscator(123456789);
            NuciTextObfuscatorOptions options = new() { UseApproximateReplacements = true };
            string obfuscatedQuery = obfuscator.Obfuscate("cats", options);

            string result = searchService.GetSearchUrl(obfuscatedQuery, "images");

            Assert.That(
                result,
                Is.EqualTo("https://duckduckgo.com/?iax=images&ia=images&q=cats"));
        }

        // ── Query normalisation ───────────────────────────────────────────────

        [Test]
        public void GivenQueryWithSurroundingWhitespace_WhenGettingSearchUrl_ThenNormalisesWhitespace()
        {
            string result1 = searchService.GetSearchUrl("  emag  laptop  ", "auto");
            string result2 = searchService.GetSearchUrl("emag laptop", "auto");

            Assert.That(result1, Is.EqualTo(result2));
        }

        [Test]
        public void GivenQueryWithMultipleSpaces_WhenGettingSearchUrl_ThenCollapsesWhitespace()
        {
            string result1 = searchService.GetSearchUrl("emag    laptop", "auto");
            string result2 = searchService.GetSearchUrl("emag laptop", "auto");

            Assert.That(result1, Is.EqualTo(result2));
        }

        [Test]
        public void GivenQueryWithZeroWidthCharacters_WhenGettingSearchUrl_ThenStripsZeroWidthCharacters()
        {
            string result1 = searchService.GetSearchUrl("emag\u200B laptop", "auto");
            string result2 = searchService.GetSearchUrl("emag laptop", "auto");

            Assert.That(result1, Is.EqualTo(result2));
        }

        // ── Text search fallback ──────────────────────────────────────────────

        [Test]
        public void GivenMultiWordQueryWithNoKeyword_WhenGettingSearchUrl_ThenReturnsTextSearchUrl()
            => Assert.That(
                searchService.GetSearchUrl("dark souls guide", "auto"),
                Does.StartWith("https://search.brave.com/search?q=")
                    .Or.StartWith("https://duckduckgo.com/?q="));

        // ── Empty variants ────────────────────────────────────────────────────

        [TestCase(" ")]
        [TestCase("\t")]
        [TestCase("\n")]
        [TestCase(" \t \n ")]
        [TestCase("\u200B")]
        [TestCase("\u200B \u200C \u200D \uFEFF")]
        [TestCase("\u00A0")]
        public void GivenBlankQuery_WhenGettingSearchUrl_ThenReturnsEmptyString(string query)
            => Assert.That(searchService.GetSearchUrl(query, "auto"), Is.Empty);

        [TestCase("images")]
        [TestCase("maps")]
        [TestCase("torrents")]
        [TestCase("videos")]
        [TestCase("text")]
        [TestCase("auto")]
        public void GivenBlankQueryWithAnySearchType_WhenGettingSearchUrl_ThenReturnsEmptyString(
            string searchType)
            => Assert.That(searchService.GetSearchUrl(string.Empty, searchType), Is.Empty);

        // ── Search type selection ─────────────────────────────────────────────

        [TestCase("images")]
        [TestCase("IMAGES")]
        [TestCase("Images")]
        [TestCase("iMaGeS")]
        public void GivenImagesSearchTypeVariants_WhenGettingSearchUrl_ThenReturnsDuckDuckGoImagesUrl(
            string searchType)
            => Assert.That(
                searchService.GetSearchUrl("Ilarion Pintilie", searchType),
                Is.EqualTo("https://duckduckgo.com/?iax=images&ia=images&q=Ilarion%20Pintilie"));

        [TestCase("maps")]
        [TestCase("MAPS")]
        [TestCase("Maps")]
        public void GivenMapsSearchTypeVariantsWithoutRoCulture_WhenGettingSearchUrl_ThenReturnsGoogleMapsUrl(
            string searchType)
            => Assert.That(
                searchService.GetSearchUrl("Bucharest", searchType),
                Does.Contain("/maps/search/Bucharest").And.Contain("google."));

        [TestCase("torrents")]
        [TestCase("TORRENTS")]
        [TestCase("Torrents")]
        public void GivenTorrentsSearchTypeVariants_WhenGettingSearchUrl_ThenReturnsYandexTorrentsUrl(
            string searchType)
            => Assert.That(
                searchService.GetSearchUrl("ubuntu", searchType),
                Is.EqualTo("https://yandex.com/search/?text=ubuntu%20Torrent"));

        [TestCase("videos")]
        [TestCase("VIDEOS")]
        [TestCase("Videos")]
        public void GivenVideosSearchTypeVariants_WhenGettingSearchUrl_ThenReturnsYewtubeUrl(
            string searchType)
            => Assert.That(
                searchService.GetSearchUrl("cats", searchType),
                Is.EqualTo("https://yewtu.be/search?q=cats"));

        [TestCase("text")]
        [TestCase("TEXT")]
        [TestCase("Text")]
        public void GivenTextSearchTypeVariants_WhenGettingSearchUrl_ThenReturnsTextSearchUrl(
            string searchType)
            => Assert.That(
                searchService.GetSearchUrl("cats", searchType),
                Does.StartWith("https://search.brave.com/search?q=")
                    .Or.StartWith("https://duckduckgo.com/?q="));

        [TestCase("auto")]
        [TestCase("AUTO")]
        [TestCase("Auto")]
        [TestCase("")]
        [TestCase(" ")]
        [TestCase(" Images")]
        [TestCase("images ")]
        [TestCase("\timages")]
        [TestCase("unknown")]
        [TestCase("image")]
        [TestCase("video")]
        [TestCase("map")]
        [TestCase("torrent")]
        public void GivenUnrecognisedSearchType_WhenGettingSearchUrl_ThenFallsBackToAutoRouting(
            string searchType)
            => Assert.That(
                searchService.GetSearchUrl("emag laptop", searchType),
                Is.EqualTo("https://emag.ro/search/laptop"));

        [TestCase(null)]
        public void GivenNullSearchType_WhenGettingSearchUrl_ThenFallsBackToAutoRouting(
            string? searchType)
            => Assert.That(
                searchService.GetSearchUrl("emag laptop", searchType!),
                Is.EqualTo("https://emag.ro/search/laptop"));

        [Test]
        public void GivenExplicitTextTypeWithKeywordQuery_WhenGettingSearchUrl_ThenKeywordRoutingIsSkipped()
            => Assert.That(
                searchService.GetSearchUrl("emag laptop", "text"),
                Does.StartWith("https://search.brave.com/search?q=")
                    .Or.StartWith("https://duckduckgo.com/?q="));

        [Test]
        public void GivenExplicitImagesTypeWithKeywordQuery_WhenGettingSearchUrl_ThenKeywordRoutingIsSkipped()
            => Assert.That(
                searchService.GetSearchUrl("emag laptop", "images"),
                Is.EqualTo("https://duckduckgo.com/?iax=images&ia=images&q=emag%20laptop"));

        [Test]
        public void GivenExplicitVideosTypeWithJiraQuery_WhenGettingSearchUrl_ThenJiraPatternIsSkipped()
            => Assert.That(
                searchService.GetSearchUrl("AAP-123", "videos"),
                Is.EqualTo("https://yewtu.be/search?q=AAP-123"));

        [Test]
        public void GivenExplicitTorrentsTypeWithMultiWordQuery_WhenGettingSearchUrl_ThenTorrentSuffixIsAppended()
            => Assert.That(
                searchService.GetSearchUrl("ubuntu linux iso", "torrents"),
                Is.EqualTo("https://yandex.com/search/?text=ubuntu%20linux%20iso%20Torrent"));

        // ── Null and whitespace handling ──────────────────────────────────────

        [Test]
        public void GivenNullQuery_WhenGettingSearchUrl_ThenANullReferenceExceptionIsThrown()
            => Assert.That(
                () => searchService.GetSearchUrl(null!, "auto"),
                Throws.InstanceOf<NullReferenceException>());

        [Test]
        public void GivenNullQueryWithImagesType_WhenGettingSearchUrl_ThenANullReferenceExceptionIsThrown()
            => Assert.That(
                () => searchService.GetSearchUrl(null!, "images"),
                Throws.InstanceOf<NullReferenceException>());

        [TestCase("  cats  ")]
        [TestCase("\tcats\n")]
        [TestCase("cats   and   dogs")]
        public void GivenPaddedQueryWithoutKeyword_WhenGettingSearchUrl_ThenWhitespaceIsNormalised(
            string query)
            => Assert.That(
                searchService.GetSearchUrl(query, "images"),
                Is.EqualTo(searchService.GetSearchUrl(query.Trim(), "images")));

        // ── Normalisation details ─────────────────────────────────────────────

        [TestCase("emag\uFEFFlaptop")]
        [TestCase("emag\u200Dlaptop")]
        [TestCase("emag\u200Blaptop")]
        [TestCase("emag\u200Claptop")]
        public void GivenKeywordFusedByZeroWidthCharacter_WhenGettingSearchUrl_ThenCharacterIsStripped(
            string query)
        {
            string result = searchService.GetSearchUrl(query, "auto");

            Assert.That(result, Does.Contain("emaglaptop"));
            Assert.That(result, Does.Not.Contain("emag.ro"));
        }

        [TestCase("emag\tlaptop", "https://emag.ro/search/laptop")]
        [TestCase("emag\nlaptop", "https://emag.ro/search/laptop")]
        [TestCase("emag\r\nlaptop", "https://emag.ro/search/laptop")]
        [TestCase("emag\u00A0laptop", "https://emag.ro/search/laptop")]
        [TestCase("\uFF45mag laptop", "https://emag.ro/search/laptop")]
        [TestCase("\uFF25\uFF2D\uFF21\uFF27 laptop", "https://emag.ro/search/laptop")]
        public void GivenQueryRequiringCompatibilityNormalisation_WhenGettingSearchUrl_ThenNormalisedFormIsUsed(
            string query, string expectedUrl)
            => Assert.That(
                searchService.GetSearchUrl(query, "auto"),
                Is.EqualTo(expectedUrl));

        [Test]
        public void GivenQueryWithLigatureNeedingNormalisation_WhenGettingSearchUrl_ThenLigatureIsExpanded()
            => Assert.That(
                searchService.GetSearchUrl("\uFB01refind laptop", "auto"),
                Does.Contain("firefind"));

        [Test]
        public void GivenQueryWithCombiningDiacriticKeyword_WhenGettingSearchUrl_ThenKeywordStillMatches()
            => Assert.That(
                searchService.GetSearchUrl("moe\u0308max scaun", "auto"),
                Is.EqualTo("https://moemax.ro/s/?s=scaun"));

        [Test]
        public void GivenQueryWithDiacriticPrefixKeyword_WhenGettingSearchUrl_ThenKeywordStillMatches()
            => Assert.That(
                searchService.GetSearchUrl("\u00e9mag laptop", "auto"),
                Is.EqualTo("https://emag.ro/search/laptop"));

        [Test]
        public void GivenQueryEndingWithZeroWidthCharacter_WhenGettingSearchUrl_ThenCharacterIsStripped()
            => Assert.That(
                searchService.GetSearchUrl("emag laptop\uFEFF", "auto"),
                Is.EqualTo("https://emag.ro/search/laptop"));

        // ── Image intent precedence and boundaries ────────────────────────────

        [TestCase("emag laptop logo")]
        [TestCase("Q42 logo")]
        [TestCase("AAP-123 image")]
        [TestCase("100 USD in EUR wallpaper")]
        [TestCase("my ip photo")]
        public void GivenImageKeywordWithHigherPriorityPattern_WhenGettingSearchUrl_ThenImagesWin(
            string query)
            => Assert.That(
                searchService.GetSearchUrl(query, "auto"),
                Does.StartWith("https://duckduckgo.com/?iax=images&ia=images&q="));

        [TestCase("emag laptop photography")]
        [TestCase("emag logos")]
        [TestCase("emag imagery")]
        public void GivenImageKeywordAsSubstring_WhenGettingSearchUrl_ThenKeywordRoutingIsUsed(
            string query)
        {
            string result = searchService.GetSearchUrl(query, "auto");

            Assert.That(result, Does.Not.StartWith("https://duckduckgo.com/?iax=images"));
            Assert.That(result, Does.StartWith("https://emag.ro/search/"));
        }

        [TestCase("NuciSearch LOGO")]
        [TestCase("NuciSearch Logo")]
        [TestCase("cute cats photo")]
        [TestCase("CATS WALLPAPER")]
        public void GivenImageKeywordAnywhereInQuery_WhenGettingSearchUrl_ThenImagesUrlIsReturned(
            string query)
            => Assert.That(
                searchService.GetSearchUrl(query, "auto"),
                Does.StartWith("https://duckduckgo.com/?iax=images&ia=images&q="));

        // ── Identifier patterns: boundaries ───────────────────────────────────

        [TestCase("AAP-0", "https://worldpay.atlassian.net/browse/AAP-0")]
        [TestCase("CP-999999", "https://worldpay.atlassian.net/browse/CP-999999")]
        [TestCase("And-42", "https://worldpay.atlassian.net/browse/AND-42")]
        [TestCase("  AAP-123  ", "https://worldpay.atlassian.net/browse/AAP-123")]
        public void GivenJiraQueryVariants_WhenGettingSearchUrl_ThenReturnsJiraUrl(
            string query, string expectedUrl)
            => Assert.That(searchService.GetSearchUrl(query, "auto"), Is.EqualTo(expectedUrl));

        [TestCase("AAP-123x")]
        [TestCase("AAP-123 extra")]
        [TestCase("AAP123")]
        [TestCase("AAP-")]
        [TestCase("-123")]
        [TestCase("XYZ-123")]
        [TestCase("AA-123")]
        [TestCase("AAP -123")]
        public void GivenInvalidJiraQuery_WhenGettingSearchUrl_ThenPlainTextSearchIsUsed(string query)
            => Assert.That(
                searchService.GetSearchUrl(query, "auto"),
                Does.Not.StartWith("https://worldpay.atlassian.net"));

        [TestCase("DE123456", "https://rally1.rallydev.com/#/search?keywords=DE123456")]
        [TestCase("F123456", "https://rally1.rallydev.com/#/search?keywords=F123456")]
        [TestCase("F12345678", "https://rally1.rallydev.com/#/search?keywords=F12345678")]
        [TestCase("US1234567", "https://rally1.rallydev.com/#/search?keywords=US1234567")]
        public void GivenRallyQueryVariants_WhenGettingSearchUrl_ThenReturnsRallyUrl(
            string query, string expectedUrl)
            => Assert.That(searchService.GetSearchUrl(query, "auto"), Is.EqualTo(expectedUrl));

        [TestCase("de123456")]
        [TestCase("DE12345")]
        [TestCase("DE123456789")]
        [TestCase("DE 123456")]
        [TestCase("DA123456")]
        [TestCase("DE12345A")]
        public void GivenInvalidRallyQuery_WhenGettingSearchUrl_ThenPlainTextSearchIsUsed(string query)
            => Assert.That(
                searchService.GetSearchUrl(query, "auto"),
                Does.Not.StartWith("https://rally1.rallydev.com"));

        [TestCase("Q0", "https://wikidata.org/wiki/Q0")]
        [TestCase("Q999999999", "https://wikidata.org/wiki/Q999999999")]
        [TestCase("  Q42  ", "https://wikidata.org/wiki/Q42")]
        public void GivenWikiDataQueryVariants_WhenGettingSearchUrl_ThenReturnsWikiDataUrl(
            string query, string expectedUrl)
            => Assert.That(searchService.GetSearchUrl(query, "auto"), Is.EqualTo(expectedUrl));

        [TestCase("Q")]
        [TestCase("Qabc")]
        [TestCase("Q1a")]
        [TestCase("1Q42")]
        [TestCase("QQ42")]
        [TestCase("Q 42")]
        public void GivenInvalidWikiDataQuery_WhenGettingSearchUrl_ThenPlainTextSearchIsUsed(string query)
            => Assert.That(
                searchService.GetSearchUrl(query, "auto"),
                Does.Not.Contain("wikidata.org/wiki/"));

        // ── Currency conversion details ───────────────────────────────────────

        [TestCase("100 USD in EUR", "https://duckduckgo.com/?q=100%20USD%20in%20EUR")]
        [TestCase("100 RON IN EUR", "https://duckduckgo.com/?q=100%20RON%20IN%20EUR")]
        [TestCase("100 usd in eur", "https://duckduckgo.com/?q=100%20USD%20in%20EUR")]
        [TestCase("0.5 USD in EUR", "https://duckduckgo.com/?q=0.5%20USD%20in%20EUR")]
        [TestCase("61,3 USD in EUR", "https://duckduckgo.com/?q=61%2C3%20USD%20in%20EUR")]
        [TestCase("100 USD in euro", "https://duckduckgo.com/?q=100%20USD%20in%20EUR")]
        [TestCase("100 USD in dolari", "https://duckduckgo.com/?q=100%20USD%20in%20USD")]
        [TestCase("100 cats in hats", "https://duckduckgo.com/?q=100%20cats%20in%20hats")]
        [TestCase("100 dolar in EUR", "https://duckduckgo.com/?q=100%20USD%20in%20EUR")]
        [TestCase("100 lire in EUR", "https://duckduckgo.com/?q=100%20GBP%20in%20EUR")]
        [TestCase("100 leu in EUR", "https://duckduckgo.com/?q=100%20RON%20in%20EUR")]
        [TestCase("100 lir\u0103 in EUR", "https://duckduckgo.com/?q=100%20GBP%20in%20EUR")]
        [TestCase("100 LEI in EUR", "https://duckduckgo.com/?q=100%20RON%20in%20EUR")]
        [TestCase("100 DOLLARS in EUR", "https://duckduckgo.com/?q=100%20USD%20in%20EUR")]
        [TestCase("200 GBP to USD", "https://duckduckgo.com/?q=200%20GBP%20to%20USD")]
        [TestCase("100 RON \u00een EUR", "https://duckduckgo.com/?q=100%20RON%20in%20EUR")]
        public void GivenCurrencyQueryVariants_WhenGettingSearchUrl_ThenReturnsDuckDuckGoConverterUrl(
            string query, string expectedUrl)
            => Assert.That(searchService.GetSearchUrl(query, "auto"), Is.EqualTo(expectedUrl));

        [TestCase("100 in EUR")]
        [TestCase(".5 USD in EUR")]
        [TestCase("USD in EUR")]
        [TestCase("100 lei extra in EUR")]
        [TestCase("hundred USD in EUR")]
        public void GivenNonCurrencyQueryOutsidePattern_WhenGettingSearchUrl_ThenNoConverterRouting(
            string query)
            => Assert.That(
                searchService.GetSearchUrl(query, "auto"),
                Does.Not.Contain("q=100%20USD").And.Not.Contain("?.q=USD"));

        // ── IP address query details ──────────────────────────────────────────

        [TestCase("my ip", "https://duckduckgo.com/?q=my%20ip")]
        [TestCase("my ip address", "https://duckduckgo.com/?q=my%20ip%20address")]
        [TestCase("current ip", "https://duckduckgo.com/?q=current%20ip")]
        [TestCase("current ip address", "https://duckduckgo.com/?q=current%20ip%20address")]
        [TestCase("My IP Address", "https://duckduckgo.com/?q=My%20IP%20Address")]
        [TestCase("  my   ip  ", "https://duckduckgo.com/?q=my%20ip")]
        [TestCase("CURRENT IP ADDRESS", "https://duckduckgo.com/?q=CURRENT%20IP%20ADDRESS")]
        public void GivenIpQueryVariants_WhenGettingSearchUrl_ThenReturnsDuckDuckGoUrl(
            string query, string expectedUrl)
            => Assert.That(searchService.GetSearchUrl(query, "auto"), Is.EqualTo(expectedUrl));

        [TestCase("myip")]
        [TestCase("your ip")]
        [TestCase("my ip please")]
        [TestCase("my ip addresses")]
        [TestCase("current ipaddress")]
        [TestCase("my i")]
        public void GivenNearIpQuery_WhenGettingSearchUrl_ThenDomainBlacklistIsNotApplied(string query)
            => Assert.That(
                searchService.GetSearchUrl(query, "auto"),
                Does.Not.Contain("-site:").And.Not.Contain("site%3A"));

        // ── Keyword routing: position, repetition, and case ───────────────────

        [Test]
        public void GivenKeywordNotFirst_WhenGettingSearchUrl_ThenKeywordIsStillStrippedAndRouted()
            => Assert.That(
                searchService.GetSearchUrl("laptop emag", "auto"),
                Is.EqualTo("https://emag.ro/search/laptop"));

        [Test]
        public void GivenKeywordRepeated_WhenGettingSearchUrl_ThenAllKeywordOccurrencesAreStripped()
            => Assert.That(
                searchService.GetSearchUrl("emag emag", "auto"),
                Is.EqualTo("https://emag.ro/search/"));

        [Test]
        public void GivenAliExpressKeywordRepeated_WhenGettingSearchUrl_ThenBothOccurrencesAreStripped()
            => Assert.That(
                searchService.GetSearchUrl("aliexpress aliexpress", "auto"),
                Is.EqualTo(
                    "https://www.aliexpress.com/w/wholesale-.html?spm=a2g0o.detail.search.0"));

        [TestCase("EMAG LAPTOP", "https://emag.ro/search/LAPTOP")]
        [TestCase("Emag Laptop", "https://emag.ro/search/Laptop")]
        [TestCase("eMaG lApToP", "https://emag.ro/search/lApToP")]
        public void GivenKeywordCaseVariants_WhenGettingSearchUrl_ThenRoutingIsCaseInsensitive(
            string query, string expectedUrl)
            => Assert.That(searchService.GetSearchUrl(query, "auto"), Is.EqualTo(expectedUrl));

        [TestCase("emagx laptop")]
        [TestCase("xemag laptop")]
        [TestCase("emag, laptop")]
        [TestCase("steamdbx laptop")]
        public void GivenKeywordAsSubstringOfAnotherWord_WhenGettingSearchUrl_ThenNoKeywordRouting(
            string query)
            => Assert.That(
                searchService.GetSearchUrl(query, "auto"),
                Does.Not.Contain("emag.ro/search").And.Not.Contain("steamdb.info"));

        [Test]
        public void GivenKeywordInMiddleOfQuery_WhenGettingSearchUrl_ThenRemainingWordsKeepTheirOrder()
            => Assert.That(
                searchService.GetSearchUrl("foo mc wiki bar", "auto"),
                Is.EqualTo("https://minecraft.wiki/?search=foo%20%20bar"));

        [Test]
        public void GivenArchWikiKeywordInMiddle_WhenGettingSearchUrl_ThenRemainingWordsKeepTheirOrder()
            => Assert.That(
                searchService.GetSearchUrl("foo arch wiki bar", "auto"),
                Is.EqualTo("https://wiki.archlinux.org/index.php?search=foo%20%20bar"));

        [Test]
        public void GivenTheElderScrollsWikiKeyword_WhenGettingSearchUrl_ThenHolyPrefixHandlingIsApplied()
            => Assert.That(
                searchService.GetSearchUrl("the elder scrolls wiki dwemer", "auto"),
                Is.EqualTo("https://en.uesp.net/wiki/Special:Search?search=the%20%20dwemer"));

        [Test]
        public void GivenSingleKeywordQuery_WhenGettingSearchUrl_ThenNoKeywordRoutingIsApplied()
        {
            string result = searchService.GetSearchUrl("emag", "auto");

            Assert.That(result, Does.Not.StartWith("https://emag.ro"));
        }

        [TestCase("wikipedia")]
        [TestCase("youtube")]
        [TestCase("facebook")]
        [TestCase("github")]
        public void GivenSingleKeywordQueryVariants_WhenGettingSearchUrl_ThenTextSearchIsUsed(string query)
            => Assert.That(
                searchService.GetSearchUrl(query, "auto"),
                Does.StartWith("https://search.brave.com/search?q=")
                    .Or.StartWith("https://duckduckgo.com/?q="));

        // ── Keyword precedence ────────────────────────────────────────────────

        [Test]
        public void GivenGithubAndEmagKeywords_WhenGettingSearchUrl_ThenEarlierBranchWins()
            => Assert.That(
                searchService.GetSearchUrl("github emag", "auto"),
                Is.EqualTo("https://emag.ro/search/github"));

        [Test]
        public void GivenAliExpressAndEmagKeywords_WhenGettingSearchUrl_ThenAliExpressWins()
            => Assert.That(
                searchService.GetSearchUrl("aliexpress emag laptop", "auto"),
                Is.EqualTo(
                    "https://www.aliexpress.com/w/wholesale-emag-laptop.html"
                    + "?spm=a2g0o.detail.search.0"));

        // ── Substring keywords (altex) ────────────────────────────────────────

        [TestCase("altex laptop", "https://altex.ro/cauta/?q=laptop")]
        [TestCase("laptop altex", "https://altex.ro/cauta/?q=laptop")]
        [TestCase("altexx laptop", "https://altex.ro/cauta/?q=x%20laptop")]
        [TestCase("xaltex laptop", "https://altex.ro/cauta/?q=x%20laptop")]
        [TestCase("ALTEX laptop", "https://altex.ro/cauta/?q=laptop")]
        public void GivenAltexContainingQuery_WhenGettingSearchUrl_ThenReturnsAltexUrl(
            string query, string expectedUrl)
            => Assert.That(searchService.GetSearchUrl(query, "auto"), Is.EqualTo(expectedUrl));

        // ── Phrygian keyword routes not covered above ─────────────────────────

        [TestCase("app store spotify")]
        [TestCase("apple store spotify")]
        [TestCase("nexus mods skyrim")]
        public void GivenMultiWordKeywordVariants_WhenGettingSearchUrl_ThenTextSearchIsUsed(
            string query)
            => Assert.That(
                searchService.GetSearchUrl(query, "auto"),
                Does.Not.Contain("apple.com").And.Not.Contain("nexusmods.com"));

        [Test]
        public void GivenAppstoreKeywordContainingExtraWords_WhenGettingSearchUrl_ThenReturnsAppStoreUrl()
            => Assert.That(
                searchService.GetSearchUrl("appstore spotify", "auto"),
                Is.EqualTo("https://apple.com/uk/search/spotify?src=globalnav"));

        // ── URL escaping ──────────────────────────────────────────────────────

        [TestCase("emag c# & .net", "https://emag.ro/search/c%23%20%26%20.net")]
        [TestCase("emag a+b", "https://emag.ro/search/a%2Bb")]
        [TestCase("emag 100%", "https://emag.ro/search/100%25")]
        [TestCase("emag ../../etc", "https://emag.ro/search/..%2F..%2Fetc")]
        [TestCase("emag a/b?c=d", "https://emag.ro/search/a%2Fb%3Fc%3Dd")]
        [TestCase("emag a~b_c-d.e", "https://emag.ro/search/a~b_c-d.e")]
        [TestCase("emag (%29", "https://emag.ro/search/%28%2529")]
        [TestCase("emag p\u0103tur\u0103", "https://emag.ro/search/p%C4%83tur%C4%83")]
        [TestCase("emag \U0001F600 cat", "https://emag.ro/search/%F0%9F%98%80%20cat")]
        [TestCase("g2a a&b", "https://g2a.com/search?query=a%26b")]
        [TestCase("olx caf\u00e9 au lait", "https://olx.ro/d/oferte/q-caf%C3%A9%20au%20lait")]
        [TestCase("auchan a+b", "https://auchan.ro/a%2Bb")]
        [TestCase("carturesti a b&c", "https://carturesti.ro/product/search/a%20b%26c")]
        public void GivenQueryWithSpecialCharacters_WhenGettingSearchUrl_ThenCharactersAreEscaped(
            string query, string expectedUrl)
            => Assert.That(searchService.GetSearchUrl(query, "auto"), Is.EqualTo(expectedUrl));

        [Test]
        public void GivenQueryWithUnicodeText_WhenGettingSearchUrl_ThenCharactersAreEscaped()
            => Assert.That(
                searchService.GetSearchUrl("emag caf\u00e9", "auto"),
                Is.EqualTo("https://emag.ro/search/caf%C3%A9"));

        [TestCase("aliexpress red shoes sale",
            "https://www.aliexpress.com/w/wholesale-red-shoes-sale.html?spm=a2g0o.detail.search.0")]
        [TestCase("aliexpress a & b",
            "https://www.aliexpress.com/w/wholesale-a-&-b.html?spm=a2g0o.detail.search.0")]
        [TestCase("aliexpress caf\u00e9",
            "https://www.aliexpress.com/w/wholesale-caf\u00e9.html?spm=a2g0o.detail.search.0")]
        public void GivenAliExpressQuery_WhenGettingSearchUrl_ThenWhitespaceBecomesHyphensUnescaped(
            string query, string expectedUrl)
            => Assert.That(searchService.GetSearchUrl(query, "auto"), Is.EqualTo(expectedUrl));

        [Test]
        public void GivenAnimaxQueryWithAmpersand_WhenGettingSearchUrl_ThenAmpersandIsEscapedAndSpaceIsPlus()
            => Assert.That(
                searchService.GetSearchUrl("animax a b&c", "auto"),
                Is.EqualTo("https://animax.ro/search?q=a+b%26c"));

        // ── Long and repeated queries ─────────────────────────────────────────

        [Test]
        public void GivenLongQuery_WhenGettingSearchUrl_ThenFullQueryIsPreserved()
        {
            string longWord = new string('a', 500);
            string query = $"emag {longWord}";

            string result = searchService.GetSearchUrl(query, "auto");

            Assert.That(result, Is.EqualTo($"https://emag.ro/search/{longWord}"));
        }

        [Test]
        public void GivenRepeatedWordsQuery_WhenGettingSearchUrl_ThenAllWordsArePreserved()
            => Assert.That(
                searchService.GetSearchUrl("emag laptop laptop laptop", "auto"),
                Is.EqualTo("https://emag.ro/search/laptop%20laptop%20laptop"));

        // ── Domain blacklists: additional triggers ────────────────────────────

        [TestCase("skyrim build", "fandom")]
        [TestCase("tes lore", "fandom")]
        [TestCase("runescape guide", "fandom")]
        [TestCase("runescape guide", "neoseeker")]
        [TestCase("runescape guide", "strategywiki")]
        [TestCase("mc tutorial", "fandom")]
        [TestCase("puzzle pirates guide", "fandom")]
        [TestCase("ypp guide", "fandom")]
        [TestCase("terraria boss", "arcenserv")]
        [TestCase("terraria boss", "neoseeker")]
        [TestCase("don't starve guide", "fextralife")]
        [TestCase("dont starve guide", "fextralife")]
        [TestCase("don't starve guide", "fandom")]
        [TestCase("STELLARIS empire guide", "stellaris.fandom.com")]
        [TestCase("grand theft mission", "grandtheftwiki.com")]
        [TestCase("grand theft mission", "gta.fandom.com")]
        [TestCase("grand theft mission", "sportskeeda.com")]
        [TestCase("kcd2 guide", "kingdom-come-deliverance.fandom.com")]
        [TestCase("kcd ii guide", "kingdom-come-deliverance.fandom.com")]
        [TestCase("kingdom come deliverance guide", "kingdomcomedeliverance.wiki.fextralife.com")]
        [TestCase("hoi iv guide", "heartsofiron.fandom.com")]
        [TestCase("hoi 4 guide", "heartsofiron.fandom.com")]
        [TestCase("heart of iron 4 guide", "heartsofiron.fandom.com")]
        public void GivenBlacklistTriggerQuery_WhenGettingTextSearchUrl_ThenBlacklistIsIncluded(
            string query, string expectedFragment)
            => Assert.That(
                searchService.GetSearchUrl(query, "auto"),
                Does.Contain(expectedFragment));

        [TestCase("gta5 mission")]
        [TestCase("skyrimx build")]
        [TestCase("hoi guide")]
        [TestCase("kcd3 guide")]
        [TestCase("kingdom come guide")]
        [TestCase("hearts of iron guide")]
        public void GivenNearMissBlacklistQuery_WhenGettingTextSearchUrl_ThenNoBlacklistIsIncluded(
            string query)
            => Assert.That(
                searchService.GetSearchUrl(query, "auto"),
                Does.Not.Contain("-site%3A").And.Not.Contain("-site:"));

        [Test]
        public void GivenCombinedBlacklistTriggers_WhenGettingTextSearchUrl_ThenAllBlacklistsAreCombined()
            => Assert.That(
                searchService.GetSearchUrl("skyrim terraria build", "auto"),
                Does.Contain("arcenserv").And.Contain("fextralife").And.Contain("fandom")
                    .And.Contain("neoseeker"));

        [Test]
        public void GivenFacebookKeywordWithBlacklistQuery_WhenGettingTextSearchUrl_ThenBlacklistIsAppendedAfterSiteFilter()
        {
            string result = searchService.GetSearchUrl("facebook skyrim", "auto");

            Assert.That(result, Does.Contain("site%3Afacebook.com%20skyrim"));
            Assert.That(result, Does.Contain("fextralife"));
        }

        [Test]
        public void GivenKeywordRouteWithBlacklistQuery_WhenGettingSearchUrl_ThenBlacklistIsNotApplied()
            => Assert.That(
                searchService.GetSearchUrl("emag skyrim laptop", "auto"),
                Is.EqualTo("https://emag.ro/search/skyrim%20laptop"));

        [Test]
        public void GivenExplicitImagesTypeWithBlacklistQuery_WhenGettingSearchUrl_ThenBlacklistIsNotApplied()
            => Assert.That(
                searchService.GetSearchUrl("skyrim build", "images"),
                Is.EqualTo("https://duckduckgo.com/?iax=images&ia=images&q=skyrim%20build"));

        // ── Logging ───────────────────────────────────────────────────────────

        [Test]
        public void GivenAQuery_WhenGettingSearchUrl_ThenStartedAndSuccessAreLogged()
        {
            RecordingLogger logger = new();
            SearchService service = new(logger);

            service.GetSearchUrl("emag laptop", "auto");

            Assert.That(logger.Entries, Has.Count.EqualTo(2));
            Assert.That(logger.Entries[0], Does.Contain("STARTED"));
            Assert.That(logger.Entries[0], Does.Contain("emag laptop"));
            Assert.That(logger.Entries[1], Does.Contain("SUCCESS"));
        }

        [Test]
        public void GivenAnEmptyQuery_WhenGettingSearchUrl_ThenStartedAndSuccessAreLoggedWithoutUrl()
        {
            RecordingLogger logger = new();
            SearchService service = new(logger);

            string result = service.GetSearchUrl(string.Empty, "auto");

            Assert.That(result, Is.Empty);
            Assert.That(logger.Entries, Has.Count.EqualTo(2));
            Assert.That(logger.Entries[0], Does.Contain("STARTED"));
            Assert.That(logger.Entries[1], Does.Contain("SUCCESS"));
            Assert.That(logger.Entries[1], Does.Not.Contain("Url"));
        }

        [Test]
        public void GivenAQuery_WhenGettingSearchUrl_ThenLogCarriesTheRawQueryAndSearchType()
        {
            RecordingLogger logger = new();
            SearchService service = new(logger);

            service.GetSearchUrl("  emag  laptop  ", "auto");

            Assert.That(logger.Entries[0], Does.Contain("emag  laptop"));
            Assert.That(logger.Entries[0], Does.Contain("SearchType"));
            Assert.That(logger.Entries[0], Does.Contain("auto"));
        }

        [Test]
        public void GivenAQuery_WhenGettingSearchUrl_ThenSuccessLogCarriesTheUrl()
        {
            RecordingLogger logger = new();
            SearchService service = new(logger);

            string url = service.GetSearchUrl("emag laptop", "auto");

            Assert.That(logger.Entries[1], Does.Contain(url));
        }

        [Test]
        public void GivenANullQuery_WhenGettingSearchUrl_ThenFailureIsLoggedAndExceptionRethrown()
        {
            RecordingLogger logger = new();
            SearchService service = new(logger);

            Assert.That(
                () => service.GetSearchUrl(null!, "auto"),
                Throws.InstanceOf<NullReferenceException>());
            Assert.That(logger.Entries, Has.Count.EqualTo(2));
            Assert.That(logger.Entries[1], Does.Contain("FAILURE"));
        }

        [Test]
        public void GivenAThrowingLogger_WhenGettingSearchUrl_ThenExceptionPropagates()
        {
            SearchService service = new(new ThrowingLogger());

            Assert.That(
                () => service.GetSearchUrl("cats", "auto"),
                Throws.InstanceOf<InvalidOperationException>());
        }
    }
}
