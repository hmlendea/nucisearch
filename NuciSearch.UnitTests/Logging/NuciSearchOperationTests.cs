using NUnit.Framework;
using NuciSearch.Logging;

namespace NuciSearch.UnitTests.Logging
{
    [TestFixture]
    public sealed class NuciSearchOperationTests
    {
        [Test]
        public static void GivenTheSearchOperation_WhenReadingTwice_ThenDistinctInstancesAreReturned()
            => Assert.That(
                ReferenceEquals(NuciSearchOperation.Search, NuciSearchOperation.Search),
                Is.False);

        [Test]
        public static void GivenTheGetCountryCodeOperation_WhenReadingTwice_ThenDistinctInstancesAreReturned()
            => Assert.That(
                ReferenceEquals(
                    NuciSearchOperation.GetCountryCode,
                    NuciSearchOperation.GetCountryCode),
                Is.False);

        [Test]
        public static void GivenDifferentOperations_WhenComparing_ThenTheyAreNotEqual()
            => Assert.That(
                NuciSearchOperation.Search,
                Is.Not.EqualTo(NuciSearchOperation.GetCountryCode));
    }
}
