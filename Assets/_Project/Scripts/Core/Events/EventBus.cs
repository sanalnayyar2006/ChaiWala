using System;
using System.Collections.Generic;
using UnityEngine;

namespace ChaiWala.Core.Events
{
    /// <summary>
    /// Publishing is allocation-free. Handler lists are copy-on-write, so subscribing or
    /// unsubscribing during a publish is safe and takes effect from the next publish.
    /// A throwing handler is logged and does not prevent the remaining handlers from running.
    /// </summary>
    public sealed class EventBus : IEventBus
    {
        private readonly Dictionary<Type, object> _channels = new();

        public void Publish<TEvent>(in TEvent payload) where TEvent : struct, IEvent
        {
            if (_channels.TryGetValue(typeof(TEvent), out var channel))
            {
                ((Channel<TEvent>)channel).Publish(payload);
            }
        }

        public IDisposable Subscribe<TEvent>(Action<TEvent> handler) where TEvent : struct, IEvent
        {
            if (handler == null)
            {
                throw new ArgumentNullException(nameof(handler));
            }

            if (!_channels.TryGetValue(typeof(TEvent), out var channel))
            {
                channel = new Channel<TEvent>();
                _channels.Add(typeof(TEvent), channel);
            }

            var typedChannel = (Channel<TEvent>)channel;
            typedChannel.Add(handler);
            return new Subscription<TEvent>(typedChannel, handler);
        }

        private sealed class Channel<TEvent> where TEvent : struct, IEvent
        {
            private Action<TEvent>[] _handlers = Array.Empty<Action<TEvent>>();

            public void Publish(in TEvent payload)
            {
                var handlers = _handlers;
                for (var i = 0; i < handlers.Length; i++)
                {
                    try
                    {
                        handlers[i](payload);
                    }
                    catch (Exception exception)
                    {
                        Debug.LogException(exception);
                    }
                }
            }

            public void Add(Action<TEvent> handler)
            {
                var updated = new Action<TEvent>[_handlers.Length + 1];
                Array.Copy(_handlers, updated, _handlers.Length);
                updated[_handlers.Length] = handler;
                _handlers = updated;
            }

            public void Remove(Action<TEvent> handler)
            {
                var index = Array.IndexOf(_handlers, handler);
                if (index < 0)
                {
                    return;
                }

                var updated = new Action<TEvent>[_handlers.Length - 1];
                Array.Copy(_handlers, 0, updated, 0, index);
                Array.Copy(_handlers, index + 1, updated, index, _handlers.Length - index - 1);
                _handlers = updated;
            }
        }

        private sealed class Subscription<TEvent> : IDisposable where TEvent : struct, IEvent
        {
            private Channel<TEvent> _channel;
            private readonly Action<TEvent> _handler;

            public Subscription(Channel<TEvent> channel, Action<TEvent> handler)
            {
                _channel = channel;
                _handler = handler;
            }

            public void Dispose()
            {
                _channel?.Remove(_handler);
                _channel = null;
            }
        }
    }
}
