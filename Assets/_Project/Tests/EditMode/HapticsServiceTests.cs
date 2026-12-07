using System;
using System.Collections.Generic;
using ChaiWala.Core.Haptics;
using ChaiWala.Core.Haptics.Platforms;
using NUnit.Framework;

namespace ChaiWala.Tests.EditMode
{
    public sealed class HapticsServiceTests
    {
        private sealed class RecordingDriver : IHapticsDriver
        {
            public List<HapticStrength> Played { get; } = new();

            public void Play(HapticStrength strength) => Played.Add(strength);
        }

        private FakeSettingsService _settings;
        private RecordingDriver _driver;
        private HapticsService _service;

        [SetUp]
        public void SetUp()
        {
            _settings = new FakeSettingsService();
            _driver = new RecordingDriver();
            _service = new HapticsService(_settings, _driver);
        }

        [Test]
        public void Play_WhenEnabled_ForwardsStrengthToDriver()
        {
            _service.Play(HapticStrength.Light);
            _service.Play(HapticStrength.Heavy);

            CollectionAssert.AreEqual(new[] { HapticStrength.Light, HapticStrength.Heavy }, _driver.Played);
        }

        [Test]
        public void Play_WhenDisabled_DoesNothing()
        {
            _settings.SetVibrationEnabled(false);

            _service.Play(HapticStrength.Medium);

            Assert.IsEmpty(_driver.Played);
        }

        [Test]
        public void Play_FollowsSettingChangesAtRuntime()
        {
            _settings.SetVibrationEnabled(false);
            _service.Play(HapticStrength.Light);
            _settings.SetVibrationEnabled(true);
            _service.Play(HapticStrength.Light);

            Assert.AreEqual(1, _driver.Played.Count);
        }

        [Test]
        public void Constructor_NullArguments_Throw()
        {
            Assert.Throws<ArgumentNullException>(() => new HapticsService(null, _driver));
            Assert.Throws<ArgumentNullException>(() => new HapticsService(_settings, null));
        }

        [Test]
        public void Factory_InEditor_ReturnsNullDriver()
        {
            Assert.IsInstanceOf<NullHapticsDriver>(HapticsDriverFactory.CreateForCurrentPlatform());
        }
    }
}
