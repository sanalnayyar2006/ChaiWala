using System;

namespace ChaiWala.Core.Lifecycle
{
    public sealed class AppLifecycle : IAppLifecycle
    {
        public event Action Suspending;

        /// <summary>Called by the app layer. A failing listener does not stop the others.</summary>
        public void NotifySuspending()
        {
            var handlers = Suspending;
            if (handlers == null)
            {
                return;
            }

            foreach (Action handler in handlers.GetInvocationList())
            {
                try
                {
                    handler();
                }
                catch (Exception exception)
                {
                    UnityEngine.Debug.LogException(exception);
                }
            }
        }
    }
}
