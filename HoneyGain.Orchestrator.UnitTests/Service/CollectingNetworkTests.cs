using System;

using NUnit.Framework;

using HoneyGain.Orchestrator.Service.Models;

namespace HoneyGain.Orchestrator.UnitTests.Service
{
    [TestFixture]
    public class CollectingNetworkTests
    {
        [TestCase("Wifi", CollectingNetwork.Wifi)]
        [TestCase("wifi", CollectingNetwork.Wifi)]
        [TestCase("WIFI", CollectingNetwork.Wifi)]
        [TestCase("MobileData", CollectingNetwork.MobileData)]
        [TestCase("mobiledata", CollectingNetwork.MobileData)]
        [TestCase("MOBILEDATA", CollectingNetwork.MobileData)]
        [TestCase("Any", CollectingNetwork.Any)]
        [TestCase("any", CollectingNetwork.Any)]
        [TestCase("ANY", CollectingNetwork.Any)]
        [TestCase("0", CollectingNetwork.Wifi)]
        [TestCase("1", CollectingNetwork.MobileData)]
        [TestCase("2", CollectingNetwork.Any)]
        public void GivenANetworkName_WhenParsingIt_ThenTheMatchingValueIsReturned(string value, CollectingNetwork expected)
        {
            bool parsed = Enum.TryParse(value, true, out CollectingNetwork network);

            Assert.That(parsed, Is.True);
            Assert.That(network, Is.EqualTo(expected));
            Assert.That(Enum.IsDefined(network), Is.True);
        }

        [TestCase("Satellite")]
        [TestCase("")]
        [TestCase("NotANetwork")]
        public void GivenAnUnknownValue_WhenTryingToParse_ThenParsingFails(string value)
        {
            bool parsed = Enum.TryParse(value, true, out CollectingNetwork network);

            Assert.That(parsed, Is.False);
            Assert.That(Enum.IsDefined(network), Is.True);
        }

        [TestCase("3", false)]
        [TestCase("-1", false)]
        [TestCase("999", false)]
        public void GivenAnUndefinedNumericValue_WhenTryingToParse_ThenParsingSucceedsButIsUndefined(string value, bool expectedDefined)
        {
            bool parsed = Enum.TryParse(value, true, out CollectingNetwork network);

            Assert.That(parsed, Is.True);
            Assert.That(Enum.IsDefined(network), Is.EqualTo(expectedDefined));
        }

        [Test]
        public void GivenAFlagCombinationValue_WhenTryingToParse_ThenParsingSucceedsWithCombinedValue()
        {
            bool parsed = Enum.TryParse("Wifi, Any", true, out CollectingNetwork network);

            Assert.That(parsed, Is.True);
            Assert.That((int)network, Is.EqualTo(2));
            Assert.That(network, Is.EqualTo(CollectingNetwork.Any));
        }

        [Test]
        public void GivenAllEnumValues_WhenEnumerating_ThenExactlyThreeValuesExistInDeclarationOrder()
        {
            CollectingNetwork[] values = Enum.GetValues<CollectingNetwork>();

            Assert.That(values.Length, Is.EqualTo(3));
            Assert.That(values[0], Is.EqualTo(CollectingNetwork.Wifi));
            Assert.That(values[1], Is.EqualTo(CollectingNetwork.MobileData));
            Assert.That(values[2], Is.EqualTo(CollectingNetwork.Any));
        }

        [TestCase(CollectingNetwork.Wifi, 0)]
        [TestCase(CollectingNetwork.MobileData, 1)]
        [TestCase(CollectingNetwork.Any, 2)]
        public void GivenEachValue_WhenCastingToInt_ThenThePersistedNumericValueIsStable(CollectingNetwork network, int expected)
        {
            Assert.That((int)network, Is.EqualTo(expected));
            Assert.That(network.ToString(), Is.EqualTo(Enum.GetName(network)));
        }

        [TestCase(CollectingNetwork.Wifi, "Wifi")]
        [TestCase(CollectingNetwork.MobileData, "MobileData")]
        [TestCase(CollectingNetwork.Any, "Any")]
        public void GivenEachValue_WhenFormatting_ThenTheDeclaredNameIsProduced(CollectingNetwork network, string expectedName)
            => Assert.That(network.ToString(), Is.EqualTo(expectedName));
    }
}
