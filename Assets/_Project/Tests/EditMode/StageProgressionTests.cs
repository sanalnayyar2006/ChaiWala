using ChaiWala.Gameplay.Economy;
using ChaiWala.Gameplay.Progression;
using ChaiWala.Gameplay.Reputation;
using NUnit.Framework;

namespace ChaiWala.Tests.EditMode
{
    public sealed class StageProgressionTests
    {
        private const float RequiredStars = 3.5f;
        private const long RequiredCoins = 1500;

        private RushTestContent _content;
        private StageDefinition _stage1;
        private StageDefinition _stage2;
        private ReputationService _reputation;
        private CoinWallet _wallet;
        private StageProgression _stages;

        [SetUp]
        public void SetUp()
        {
            _content = new RushTestContent();
            _stage2 = _content.Stage(2, RequiredStars, RequiredCoins);
            _stage1 = _content.Stage(1);
            _reputation = new ReputationService(_content.Reputation());
            _wallet = new CoinWallet(0);
            _stages = new StageProgression(new FakeContentDatabase(_stage2, _stage1), _wallet, _reputation);
        }

        [TearDown]
        public void TearDown() => _content.DestroyAll();

        [Test]
        public void StartsAtLowestNumberedStage()
        {
            Assert.AreSame(_stage1, _stages.Current);
            Assert.AreSame(_stage2, _stages.Check().Next);
        }

        [Test]
        public void Check_ReportsEachMissingRequirement()
        {
            _wallet.Add(RequiredCoins);

            var check = _stages.Check();

            Assert.IsFalse(check.ReputationMet);
            Assert.IsTrue(check.CoinsMet);
            Assert.IsFalse(check.CanAdvance);
        }

        [Test]
        public void TryAdvance_Ready_SpendsCoinsAndMovesUp()
        {
            _reputation.RecordDay(RequiredStars, 1);
            _wallet.Add(RequiredCoins + 200);
            StageDefinition advancedTo = null;
            _stages.Advanced += stage => advancedTo = stage;

            Assert.IsTrue(_stages.TryAdvance());

            Assert.AreSame(_stage2, _stages.Current);
            Assert.AreSame(_stage2, advancedTo);
            Assert.AreEqual(200, _wallet.Balance);
        }

        [Test]
        public void TryAdvance_NotEnoughCoins_ChangesNothing()
        {
            _reputation.RecordDay(5f, 1);
            _wallet.Add(RequiredCoins - 1);

            Assert.IsFalse(_stages.TryAdvance());

            Assert.AreSame(_stage1, _stages.Current);
            Assert.AreEqual(RequiredCoins - 1, _wallet.Balance);
        }

        [Test]
        public void TryAdvance_LowReputation_ChangesNothing()
        {
            _reputation.RecordDay(3.4f, 1);
            _wallet.Add(RequiredCoins);

            Assert.IsFalse(_stages.TryAdvance());

            Assert.AreSame(_stage1, _stages.Current);
            Assert.AreEqual(RequiredCoins, _wallet.Balance);
        }

        [Test]
        public void Reputation_IsComparedAtTheShownDecimal()
        {
            _reputation.RecordDay(3.45f, 1);

            Assert.IsTrue(_stages.Check().ReputationMet);
        }

        [Test]
        public void FinalStage_CannotAdvance()
        {
            _stages.Restore(_stage2);
            _reputation.RecordDay(5f, 1);
            _wallet.Add(RequiredCoins);

            var check = _stages.Check();

            Assert.IsTrue(check.IsFinalStage);
            Assert.IsFalse(_stages.TryAdvance());
            Assert.AreSame(_stage2, _stages.Current);
        }
    }
}
