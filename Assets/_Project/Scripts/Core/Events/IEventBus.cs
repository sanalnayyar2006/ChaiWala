using System;

namespace ChaiWala.Core.Events
{
    /// <summary>
    /// Typed publish/subscribe channel between decoupled systems. Main thread only.
    /// </summary>
    public interface IEventBus
    {
        void Publish<TEvent>(in TEvent payload) where TEvent : struct, IEvent;

        /// <returns>A token that removes the subscription when disposed.</returns>
        IDisposable Subscribe<TEvent>(Action<TEvent> handler) where TEvent : struct, IEvent;
    }
}
