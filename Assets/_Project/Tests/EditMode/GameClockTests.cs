using System;
using System.Collections.Generic;
using ChaiWala.Core.Clock;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace ChaiWala.Tests.EditMode
{
    public sealed class GameClockTests
    {
        private const float StartHour = 8f;
        private const float EndHour = 18f;
        private const float SecondsPerDay = 100f; // 10 in-game hours / 100 s = 0.1 h per second
        private const float Tolerance = 1e-4f;

        private TimeConfig _config;
        private GameClock _clock;

        [SetUp]
        public void SetUp()
        {
            _config = CreateConfig(StartHour, EndHour, SecondsPerDay);
            _clock = new GameClock(_config);
        }

        [TearDown]
        public void TearDown()
        {
            UnityEngine.Object.DestroyImmediate(_config);
        }

        [Test]
        public void Restore_InactiveDay_NextDayFollowsIt()
        {
            _clock.Restore(4, 12f, isDayActive: false);

            Assert.AreEqual(4, _clock.Day);
            Assert.IsFalse(_clock.IsDayActive);
            _clock.StartNextDay();
            Assert.AreEqual(5, _clock.Day);
            Assert.AreEqual(StartHour, _clock.TimeOfDayHours);
        }

        [Test]
        public void Restore_ActiveDay_ContinuesFromSavedTimeWithoutEvents()
        {
            var events = 0;
            _clock.DayStarted += _ => events++;
            _clock.DayEnded += _ => events++;

            _clock.Restore(2, 9.5f, isDayActive: true);

            Assert.AreEqual(0, events);
            Assert.IsTrue(_clock.IsDayActive);
            Assert.AreEqual(9.5f, _clock.TimeOfDayHours, Tolerance);
            _clock.Tick(5f);
            Assert.AreEqual(10f, _clock.TimeOfDayHours, Tolerance);
        }

        [Test]
        public void Restore_ClampsTimeToTheDay()
        {
            _clock.Restore(1, EndHour + 5f, isDayActive: true);
            Assert.AreEqual(EndHour, _clock.TimeOfDayHours, Tolerance);

            _clock.Restore(1, float.NaN, isDayActive: true);
            Assert.AreEqual(StartHour, _clock.TimeOfDayHours, Tolerance);
        }

        [Test]
        public void Restore_NegativeDay_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _clock.Restore(-1, StartHour, false));
        }

        [Test]
        public void InitialState_NoDayActive()
        {
            Assert.AreEqual(0, _clock.Day);
            Assert.IsFalse(_clock.IsDayActive);
            Assert.AreEqual(StartHour, _clock.TimeOfDayHours);
        }

        [Test]
        public void Tick_BeforeDayStarts_DoesNotAdvance()
        {
            _clock.Tick(10f);

            Assert.AreEqual(StartHour, _clock.TimeOfDayHours);
        }

        [Test]
        public void StartNextDay_IncrementsDay_AndRaisesEvent()
        {
            var started = new List<int>();
            _clock.DayStarted += started.Add;

            _clock.StartNextDay();

            Assert.AreEqual(1, _clock.Day);
            Assert.IsTrue(_clock.IsDayActive);
            CollectionAssert.AreEqual(new[] { 1 }, started);
        }

        [Test]
        public void Tick_AdvancesProportionally()
        {
            _clock.StartNextDay();

            _clock.Tick(25f);

            Assert.AreEqual(10.5f, _clock.TimeOfDayHours, Tolerance);
            Assert.AreEqual(0.25f, _clock.DayProgress, Tolerance);
        }

        [Test]
        public void ReachingEndHour_EndsDayOnce_AndClamps()
        {
            var ended = new List<int>();
            _clock.DayEnded += ended.Add;
            _clock.StartNextDay();

            _clock.Tick(500f);
            _clock.Tick(10f);

            Assert.AreEqual(EndHour, _clock.TimeOfDayHours);
            Assert.AreEqual(1f, _clock.DayProgress, Tolerance);
            Assert.IsFalse(_clock.IsDayActive);
            CollectionAssert.AreEqual(new[] { 1 }, ended);
        }

        [Test]
        public void NextDay_StartsAtStartHour()
        {
            _clock.StartNextDay();
            _clock.Tick(SecondsPerDay);

            _clock.StartNextDay();

            Assert.AreEqual(2, _clock.Day);
            Assert.AreEqual(StartHour, _clock.TimeOfDayHours);
        }

        [Test]
        public void StartNextDay_WhileActive_Throws()
        {
            _clock.StartNextDay();

            Assert.Throws<InvalidOperationException>(() => _clock.StartNextDay());
        }

        [Test]
        public void Pause_StopsAdvancing_ResumeContinues()
        {
            _clock.StartNextDay();

            _clock.Pause();
            _clock.Tick(10f);
            Assert.AreEqual(StartHour, _clock.TimeOfDayHours);

            _clock.Resume();
            _clock.Tick(10f);
            Assert.AreEqual(StartHour + 1f, _clock.TimeOfDayHours, Tolerance);
        }

        [Test]
        public void NegativeDelta_IsIgnored()
        {
            _clock.StartNextDay();

            _clock.Tick(-5f);

            Assert.AreEqual(StartHour, _clock.TimeOfDayHours);
        }

        [Test]
        public void InvalidConfig_Throws()
        {
            var invalid = CreateConfig(18f, 8f, SecondsPerDay);
            try
            {
                Assert.Throws<ArgumentException>(() => new GameClock(invalid));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(invalid);
            }
        }

        private static TimeConfig CreateConfig(float startHour, float endHour, float secondsPerDay)
        {
            var config = ScriptableObject.CreateInstance<TimeConfig>();
            var serialized = new SerializedObject(config);
            serialized.FindProperty("_dayStartHour").floatValue = startHour;
            serialized.FindProperty("_dayEndHour").floatValue = endHour;
            serialized.FindProperty("_activeSecondsPerDay").floatValue = secondsPerDay;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return config;
        }
    }
}
