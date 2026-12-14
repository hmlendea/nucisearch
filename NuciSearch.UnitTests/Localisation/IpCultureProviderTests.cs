using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Localization;
using Moq;
using NUnit.Framework;
using NuciSearch.Localisation;
using NuciSearch.Services;

namespace NuciSearch.UnitTests.Localisation
{
    [TestFixture]
    public sealed class IpCultureProviderTests
    {
        private Mock<IGeolocationService> geolocationMock = null!;

        [SetUp]
        public void SetUp() => geolocationMock = new Mock<IGeolocationService>();

        [TestCase("RO", "ro-RO")]
        [TestCase("GB", "en-GB")]
        [TestCase("US", "en-GB")]
        [TestCase("FR", "en-GB")]
        [TestCase("DE", "en-GB")]
        [TestCase("ro", "en-GB")]
        [TestCase("Ro", "en-GB")]
        [TestCase("rO", "en-GB")]
        [TestCase("", "en-GB")]
        [TestCase(" RO", "en-GB")]
        [TestCase("RO ", "en-GB")]
        [TestCase("ROU", "en-GB")]
        public async Task GivenACountryCode_WhenDeterminingCulture_ThenMatchingCultureIsReturned(
            string countryCode, string expectedCulture)
        {
            geolocationMock
                .Setup(service => service.GetCountryCodeAsync(It.IsAny<string>()))
                .ReturnsAsync(countryCode);
            IpCultureProvider provider = new(geolocationMock.Object);
            DefaultHttpContext httpContext = BuildHttpContext(remoteIp: "203.0.113.7");

            ProviderCultureResult? result =
                await provider.DetermineProviderCultureResult(httpContext);

            Assert.That(result?.Cultures, Is.EqualTo(new[] { expectedCulture }));
            Assert.That(result?.UICultures, Is.EqualTo(new[] { expectedCulture }));
        }

        [Test]
        public async Task GivenARemoteIp_WhenDeterminingCulture_ThenRemoteIpIsResolved()
        {
            string? capturedIp = null;
            geolocationMock
                .Setup(service => service.GetCountryCodeAsync(It.IsAny<string>()))
                .Callback<string>(ip => capturedIp = ip)
                .ReturnsAsync("GB");
            IpCultureProvider provider = new(geolocationMock.Object);
            DefaultHttpContext httpContext = BuildHttpContext(remoteIp: "198.51.100.9");

            await provider.DetermineProviderCultureResult(httpContext);

            Assert.That(capturedIp, Is.EqualTo("198.51.100.9"));
        }

        [Test]
        public async Task GivenAForwardedForHeader_WhenDeterminingCulture_ThenFirstForwardedIpIsResolved()
        {
            string? capturedIp = null;
            geolocationMock
                .Setup(service => service.GetCountryCodeAsync(It.IsAny<string>()))
                .Callback<string>(ip => capturedIp = ip)
                .ReturnsAsync("RO");
            IpCultureProvider provider = new(geolocationMock.Object);
            DefaultHttpContext httpContext = BuildHttpContext(
                remoteIp: "198.51.100.9", forwardedFor: "203.0.113.7, 70.41.3.18");

            ProviderCultureResult? result =
                await provider.DetermineProviderCultureResult(httpContext);

            Assert.That(capturedIp, Is.EqualTo("203.0.113.7"));
            Assert.That(result?.Cultures, Is.EqualTo(new[] { "ro-RO" }));
        }

        [TestCase("203.0.113.7")]
        [TestCase("203.0.113.7, 70.41.3.18")]
        [TestCase("  203.0.113.7  , 70.41.3.18")]
        [TestCase("203.0.113.7,")]
        [TestCase(",203.0.113.7")]
        public async Task GivenAForwardedForValue_WhenDeterminingCulture_ThenFirstSegmentIsResolved(
            string forwardedFor)
        {
            string? capturedIp = null;
            geolocationMock
                .Setup(service => service.GetCountryCodeAsync(It.IsAny<string>()))
                .Callback<string>(ip => capturedIp = ip)
                .ReturnsAsync("GB");
            IpCultureProvider provider = new(geolocationMock.Object);
            DefaultHttpContext httpContext = BuildHttpContext(
                remoteIp: "198.51.100.9", forwardedFor: forwardedFor);

            await provider.DetermineProviderCultureResult(httpContext);

            string expectedFirst = forwardedFor.Split(',')[0].Trim();
            string expected = string.IsNullOrEmpty(expectedFirst) ? "198.51.100.9" : expectedFirst;
            Assert.That(capturedIp, Is.EqualTo(expected));
        }

        [TestCase("")]
        [TestCase("   ")]
        [TestCase(",")]
        [TestCase(" , ")]
        public async Task GivenABlankForwardedForHeader_WhenDeterminingCulture_ThenRemoteIpIsResolved(
            string forwardedFor)
        {
            string? capturedIp = null;
            geolocationMock
                .Setup(service => service.GetCountryCodeAsync(It.IsAny<string>()))
                .Callback<string>(ip => capturedIp = ip)
                .ReturnsAsync("GB");
            IpCultureProvider provider = new(geolocationMock.Object);
            DefaultHttpContext httpContext = BuildHttpContext(
                remoteIp: "198.51.100.9", forwardedFor: forwardedFor);

            await provider.DetermineProviderCultureResult(httpContext);

            Assert.That(capturedIp, Is.EqualTo("198.51.100.9"));
        }

        [Test]
        public async Task GivenNoRemoteIpAndNoForwardedFor_WhenDeterminingCulture_ThenEmptyIpIsResolved()
        {
            string? capturedIp = null;
            geolocationMock
                .Setup(service => service.GetCountryCodeAsync(It.IsAny<string>()))
                .Callback<string>(ip => capturedIp = ip)
                .ReturnsAsync("GB");
            IpCultureProvider provider = new(geolocationMock.Object);
            DefaultHttpContext httpContext = new();

            await provider.DetermineProviderCultureResult(httpContext);

            Assert.That(capturedIp, Is.EqualTo(string.Empty));
        }

        [Test]
        public async Task GivenAnIpv6RemoteIp_WhenDeterminingCulture_ThenIpv6TextIsResolved()
        {
            string? capturedIp = null;
            geolocationMock
                .Setup(service => service.GetCountryCodeAsync(It.IsAny<string>()))
                .Callback<string>(ip => capturedIp = ip)
                .ReturnsAsync("GB");
            IpCultureProvider provider = new(geolocationMock.Object);
            DefaultHttpContext httpContext = BuildHttpContext(remoteIp: "2001:db8::42");

            await provider.DetermineProviderCultureResult(httpContext);

            Assert.That(capturedIp, Is.EqualTo("2001:db8::42"));
        }

        private static DefaultHttpContext BuildHttpContext(string? remoteIp, string? forwardedFor = null)
        {
            DefaultHttpContext httpContext = new();

            if (remoteIp is not null)
            {
                httpContext.Connection.RemoteIpAddress = System.Net.IPAddress.Parse(remoteIp);
            }

            if (forwardedFor is not null)
            {
                httpContext.Request.Headers["X-Forwarded-For"] = forwardedFor;
            }

            return httpContext;
        }
    }
}
