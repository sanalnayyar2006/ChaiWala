using System;
using ChaiWala.Gameplay.Rush;

namespace ChaiWala.Gameplay.Tutorial
{
    public enum GuidedStep
    {
        None,

        /// <summary>Tap the first customer to take their order.</summary>
        TakeOrder,

        /// <summary>Tap the stove to brew the order.</summary>
        Brew,

        /// <summary>Wait for the cup, then tap the stove again to serve.</summary>
        Serve,
    }

    /// <summary>
    /// The first day's guided steps: take an order, brew it, serve it. While the next tap is due and
    /// nothing is moving, <see cref="IsHolding"/> is true so the rush can wait for the player.
    /// </summary>
    public sealed class GuidedTutorial
    {
        private readonly ITutorialProgress _progress;

        public GuidedTutorial(ITutorialProgress progress)
        {
            _progress = progress ?? throw new ArgumentNullException(nameof(progress));
        }

        public GuidedStep Step { get; private set; }

        public bool IsHolding { get; private set; }

        /// <summary>Raised when the steps end, whether finished or skipped.</summary>
        public event Action Ended;

        /// <summary>Starts the steps for a fresh first rush; does nothing if they are already done.</summary>
        public void Begin()
        {
            Step = _progress.GuidedDone ? GuidedStep.None : GuidedStep.TakeOrder;
            IsHolding = false;
        }

        public void Skip() => End();

        /// <param name="customerWaiting">A customer is at the front of the line waiting to order.</param>
        public void Update(ServiceFlow service, bool customerWaiting)
        {
            if (service == null)
            {
                throw new ArgumentNullException(nameof(service));
            }

            switch (Step)
            {
                case GuidedStep.TakeOrder:
                    if (service.CurrentCustomer is { State: CustomerState.OrderTaken })
                    {
                        Step = GuidedStep.Brew;
                        Update(service, customerWaiting);
                        return;
                    }

                    IsHolding = service.Step == ServiceStep.Idle && customerWaiting;
                    break;
                case GuidedStep.Brew:
                    if (service.Step is ServiceStep.WalkingToBrew or ServiceStep.Brewing)
                    {
                        Step = GuidedStep.Serve;
                        IsHolding = false;
                        return;
                    }

                    IsHolding = service.Step == ServiceStep.HoldingOrder;
                    break;
                case GuidedStep.Serve:
                    IsHolding = false;
                    if (service.Step == ServiceStep.Idle)
                    {
                        End();
                    }

                    break;
            }
        }

        private void End()
        {
            if (Step == GuidedStep.None)
            {
                return;
            }

            Step = GuidedStep.None;
            IsHolding = false;
            _progress.FinishGuided();
            Ended?.Invoke();
        }
    }
}
