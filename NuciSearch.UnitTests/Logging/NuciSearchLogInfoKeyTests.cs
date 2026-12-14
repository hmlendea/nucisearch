using NUnit.Framework;
using NuciLog.Core;
using NuciSearch.Logging;

namespace NuciSearch.UnitTests.Logging
{
    [TestFixture]
    public sealed class NuciSearchLogInfoKeyTests
    {
        [Test]
        public static void GivenTheIpAddressKey_WhenReadingTwice_ThenEqualDistinctInstancesAreReturned()
        {
            LogInfoKey first = NuciSearchLogInfoKey.IpAddress;
            LogInfoKey second = NuciSearchLogInfoKey.IpAddress;

            Assert.That(first, Is.EqualTo(second));
            Assert.That(ReferenceEquals(first, second), Is.False);
        }

        [Test]
        public static void GivenTheQueryKey_WhenReadingTwice_ThenEqualDistinctInstancesAreReturned()
        {
            LogInfoKey first = NuciSearchLogInfoKey.Query;
            LogInfoKey second = NuciSearchLogInfoKey.Query;

            Assert.That(first, Is.EqualTo(second));
            Assert.That(ReferenceEquals(first, second), Is.False);
        }

        [Test]
        public static void GivenTheSearchTypeKey_WhenReadingTwice_ThenEqualDistinctInstancesAreReturned()
        {
            LogInfoKey first = NuciSearchLogInfoKey.SearchType;
            LogInfoKey second = NuciSearchLogInfoKey.SearchType;

            Assert.That(first, Is.EqualTo(second));
            Assert.That(ReferenceEquals(first, second), Is.False);
        }

        [Test]
        public static void GivenTheUrlKey_WhenReadingTwice_ThenEqualDistinctInstancesAreReturned()
        {
            LogInfoKey first = NuciSearchLogInfoKey.Url;
            LogInfoKey second = NuciSearchLogInfoKey.Url;

            Assert.That(first, Is.EqualTo(second));
            Assert.That(ReferenceEquals(first, second), Is.False);
        }

        [TestCase(0)]
        [TestCase(1)]
        [TestCase(2)]
        [TestCase(3)]
        public static void GivenTwoDifferentKeys_WhenComparing_ThenTheyAreNotEqual(int selector)
        {
            LogInfoKey[] keys =
            [
                NuciSearchLogInfoKey.IpAddress,
                NuciSearchLogInfoKey.Query,
                NuciSearchLogInfoKey.SearchType,
                NuciSearchLogInfoKey.Url
            ];

            for (int other = 0; other < keys.Length; other++)
            {
                if (other != selector)
                {
                    Assert.That(keys[selector], Is.Not.EqualTo(keys[other]));
                }
            }
        }
    }
}
