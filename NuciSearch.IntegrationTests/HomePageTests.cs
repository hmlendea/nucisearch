using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using FluentAssertions;
using NUnit.Framework;

namespace NuciSearch.IntegrationTests
{
    [TestFixture]
    public sealed class HomePageTests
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
        public async Task GivenRootPath_WhenGettingHomePage_ThenReturnsOkWithHtmlContentType()
        {
            HttpResponseMessage response = await client.GetAsync("/");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            response.Content.Headers.ContentType?.MediaType.Should().Be("text/html");
        }

        [Test]
        public async Task GivenRootPath_WhenGettingHomePage_ThenBodyContainsSearchShell()
        {
            string body = await client.GetStringAsync("/");

            body.Should().Contain("<!DOCTYPE html>")
                .And.Contain("<html lang=")
                .And.Contain("blazor.web");
        }

        [Test]
        public async Task GivenRootPath_WhenGettingHomePage_ThenHeadContainsTitleAndOpenSearchLink()
        {
            string body = await client.GetStringAsync("/");

            body.Should().Contain("type=\"application/opensearchdescription+xml\"");
            body.Should().Contain("href=\"/opensearch.xml\"");
            body.Should().Contain("styles/main.css");
        }

        [Test]
        public async Task GivenRootPath_WhenGettingHomePage_ThenBodyContainsBlazorScript()
        {
            string body = await client.GetStringAsync("/");

            body.Should().Contain("blazor.web");
            body.Should().Contain("autostart=\"false\"");
            body.Should().Contain("silent-reconnect");
            body.Should().Contain("blazor-focus-on-navigate");
            body.Should().NotContain("components-reconnect-modal");
        }

        [Test]
        public async Task GivenSearchQueryParameter_WhenGettingHomePage_ThenPageStillRenders()
        {
            string body = await client.GetStringAsync("/?q=cats");

            body.Should().Contain("<html lang=")
                .And.Contain("blazor.web");
        }

        [TestCase("cats")]
        [TestCase("emag%20laptop")]
        [TestCase("AAP-123")]
        [TestCase("Q42")]
        [TestCase("100%20USD%20in%20EUR")]
        public async Task GivenASearchQuery_WhenGettingHomePage_ThenPageStillRenders(string query)
        {
            string body = await client.GetStringAsync($"/?q={query}");

            body.Should().Contain("<!DOCTYPE html>");
        }

        [Test]
        public async Task GivenEmptySearchQueryParameter_WhenGettingHomePage_ThenPageStillRenders()
        {
            string body = await client.GetStringAsync("/?q=");

            body.Should().Contain("<!DOCTYPE html>");
        }

        [Test]
        public async Task GivenWhitespaceSearchQueryParameter_WhenGettingHomePage_ThenPageStillRenders()
        {
            string body = await client.GetStringAsync("/?q=%20%20%20");

            body.Should().Contain("<!DOCTYPE html>");
        }
    }

    [TestFixture]
    public sealed class NotFoundPageTests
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
        public async Task GivenUnknownPath_WhenGettingPage_ThenNotFoundStatusIsReturned()
        {
            HttpResponseMessage response = await client.GetAsync(
                "/definitely-not-a-real-route-12345");

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [TestCase("/unknown")]
        [TestCase("/nonexistent/page")]
        [TestCase("/favicon.ico")]
        [TestCase("/missing.css")]
        public async Task GivenAnUnknownPath_WhenGettingPage_ThenNotFoundStatusIsReturned(
            string path)
        {
            HttpResponseMessage response = await client.GetAsync(path);

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Test]
        public async Task GivenNotFoundPath_WhenGettingPage_ThenEnglishContentIsRendered()
        {
            string body = await client.GetStringAsync("/not-found");

            body.Should().Contain("Not Found");
            body.Should().Contain(
                "Sorry, the content you are looking for does not exist.");
        }
    }
}
