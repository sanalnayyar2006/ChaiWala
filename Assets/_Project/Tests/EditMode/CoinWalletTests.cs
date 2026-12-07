using System;
using ChaiWala.Gameplay.Economy;
using NUnit.Framework;

namespace ChaiWala.Tests.EditMode
{
    public sealed class CoinWalletTests
    {
        [Test]
        public void StartsWithBalance()
        {
            Assert.AreEqual(200, new CoinWallet(200).Balance);
        }

        [Test]
        public void NegativeStart_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new CoinWallet(-1));
        }

        [Test]
        public void Add_IncreasesAndNotifies()
        {
            var wallet = new CoinWallet(10);
            long notified = -1;
            wallet.Changed += balance => notified = balance;

            wallet.Add(5);

            Assert.AreEqual(15, wallet.Balance);
            Assert.AreEqual(15, notified);
        }

        [Test]
        public void Add_Zero_DoesNotNotify()
        {
            var wallet = new CoinWallet(10);
            var calls = 0;
            wallet.Changed += _ => calls++;

            wallet.Add(0);

            Assert.AreEqual(0, calls);
        }

        [Test]
        public void Add_Saturates()
        {
            var wallet = new CoinWallet(long.MaxValue - 1);
            wallet.Add(10);
            Assert.AreEqual(long.MaxValue, wallet.Balance);
        }

        [Test]
        public void TrySpend_EnoughCoins_Deducts()
        {
            var wallet = new CoinWallet(10);
            Assert.IsTrue(wallet.TrySpend(4));
            Assert.AreEqual(6, wallet.Balance);
        }

        [Test]
        public void TrySpend_NotEnough_LeavesBalance()
        {
            var wallet = new CoinWallet(3);
            Assert.IsFalse(wallet.TrySpend(4));
            Assert.AreEqual(3, wallet.Balance);
        }

        [Test]
        public void NegativeAmounts_Throw()
        {
            var wallet = new CoinWallet(3);
            Assert.Throws<ArgumentOutOfRangeException>(() => wallet.Add(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => wallet.TrySpend(-1));
        }
    }
}
