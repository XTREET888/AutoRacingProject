using System;
using NUnit.Framework;
using UnitLab_4.Services;

namespace UnitLab_4.Tests
{
    [TestFixture]
    public class RaceEventServiceTests
    {
        [Test]
        public void GetRaceTypeByNumber_WhenValidNumber_ReturnsRaceType()
        {
            var service = new RaceEventService();
            Assert.That(service.GetRaceTypeByNumber(1), Is.EqualTo("Драг-рейсинг"));
            Assert.That(service.GetRaceTypeByNumber(3), Is.EqualTo("Ралли"));
        }

        [Test]
        public void GetRaceTypeByNumber_WhenInvalidNumber_ReturnsEmpty()
        {
            var service = new RaceEventService();
            Assert.That(service.GetRaceTypeByNumber(0), Is.EqualTo(string.Empty));
            Assert.That(service.GetRaceTypeByNumber(8), Is.EqualTo(string.Empty));
        }

        [Test]
        public void GetMaxParticipants_ForDragRacing_Returns2()
        {
            var service = new RaceEventService();
            Assert.That(service.GetMaxParticipants("Драг-рейсинг"), Is.EqualTo(2));
        }

        [Test]
        public void GetMaxParticipants_ForRally_Returns50()
        {
            var service = new RaceEventService();
            Assert.That(service.GetMaxParticipants("Ралли"), Is.EqualTo(50));
        }

        [Test]
        public void GetMaxParticipants_ForUnknownType_Returns0()
        {
            var service = new RaceEventService();
            Assert.That(service.GetMaxParticipants("Неизвестный тип"), Is.EqualTo(0));
        }
    }
}