using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using FluentAssertions;
using NUnit.Framework;

namespace NuciSearch.IntegrationTests
{
    [TestFixture]
    public sealed class OpenSearchDescriptionTests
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

        [Test]
        public async Task GivenOpenSearchPath_WhenGettingDescription_ThenReturnsOkWithXmlContentType()
        {
            HttpResponseMessage response = await client.GetAsync("/opensearch.xml");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            response.Content.Headers.ContentType?.MediaType
                .Should().Be("application/opensearchdescription+xml");
        }

        [Test]
        public async Task GivenOpenSearchPath_WhenGettingDescription_ThenBodyContainsDeclarationAndShortName()
        {
            string body = await client.GetStringAsync("/opensearch.xml");

            body.Should().StartWith("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
            body.Should().Contain("<ShortName>NuciSearch</ShortName>");
        }

        [Test]
        public async Task GivenOpenSearchPath_WhenGettingDescription_ThenBodyContainsUrlTemplateAndEncoding()
        {
            string body = await client.GetStringAsync("/opensearch.xml");

            body.Should().Contain("type=\"text/html\"")
                .And.Contain("method=\"get\"")
                .And.Contain("template=\"https://search.nucilandia.ro/?q={searchTerms}\"")
                .And.Contain("type=\"application/opensearchdescription+xml\"")
                .And.Contain("rel=\"self\"")
                .And.Contain("template=\"https://search.nucilandia.ro/opensearch.xml\"");
            body.Should().Contain("<InputEncoding>UTF-8</InputEncoding>");
        }

        [Test]
        public async Task GivenOpenSearchPath_WhenGettingDescription_ThenBodyContainsEnglishDescriptionAndImage()
        {
            string body = await client.GetStringAsync("/opensearch.xml");

            body.Should().Contain("<Description>Search the web with NuciSearch</Description>");
            body.Should().Contain(
                "<Image width=\"64\" height=\"64\" type=\"image/png\">"
                + "https://search.nucilandia.ro/assets/logo.png</Image>");
        }

        [Test]
        public async Task GivenOpenSearchPath_WhenGettingDescriptionRepeatedly_ThenResponsesAreIdentical()
        {
            string first = await client.GetStringAsync("/opensearch.xml");
            string second = await client.GetStringAsync("/opensearch.xml");

            second.Should().Be(first);
        }

        [TestCase("POST")]
        [TestCase("PUT")]
        [TestCase("DELETE")]
        public async Task GivenOpenSearchPath_WhenUsingANonGetVerb_ThenRequestIsRejected(
            string method)
        {
            HttpResponseMessage response = await client.SendAsync(
                new HttpRequestMessage(
                    new HttpMethod(method), "/opensearch.xml"));

            response.StatusCode.Should().NotBe(HttpStatusCode.OK);
        }
    }

    [TestFixture]
    public sealed class RequestLocalisationTests
    {
        [Test]
        public async Task GivenBritishCountryCode_WhenGettingOpenSearch_ThenEnglishDescriptionIsServed()
        {
            using NuciSearchTestFactory factory = new("GB");
            HttpClient client = factory.CreateClient("203.0.113.7");

            string body = await client.GetStringAsync("/opensearch.xml");

            body.Should().Contain("Search the web with NuciSearch");
        }

        [Test]
        public async Task GivenRomanianCountryCode_WhenGettingOpenSearch_ThenRomanianDescriptionIsServed()
        {
            using NuciSearchTestFactory factory = new("RO");
            HttpClient client = factory.CreateClient("203.0.113.7");

            string body = await client.GetStringAsync("/opensearch.xml");

            body.Should().Contain("Caută pe web cu NuciSearch");
        }

        [TestCase("US")]
        [TestCase("FR")]
        [TestCase("DE")]
        [TestCase("MD")]
        public async Task GivenANonRomanianCountryCode_WhenGettingOpenSearch_ThenEnglishDescriptionIsServed(
            string countryCode)
        {
            using NuciSearchTestFactory factory = new(countryCode);
            HttpClient client = factory.CreateClient("203.0.113.7");

            string body = await client.GetStringAsync("/opensearch.xml");

            body.Should().Contain("Search the web with NuciSearch");
        }

        [TestCase("RO")]
        [TestCase("GB")]
        [TestCase("US")]
        public async Task GivenACountryCode_WhenGettingHomePage_ThenHtmlLanguageIsSupported(
            string countryCode)
        {
            using NuciSearchTestFactory factory = new(countryCode);
            HttpClient client = factory.CreateClient("203.0.113.7");

            string body = await client.GetStringAsync("/");

            body.Should().MatchRegex("(lang=\"en\"|lang=\"ro\")");
        }
    }
}
