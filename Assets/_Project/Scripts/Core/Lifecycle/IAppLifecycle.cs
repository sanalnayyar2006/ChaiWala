using System;

namespace ChaiWala.Core.Lifecycle
{
    /// <summary>App-wide lifecycle notifications for systems that live in scenes.</summary>
    public interface IAppLifecycle
    {
        /// <summary>
        /// The app is being backgrounded or is quitting. Mobile OSes may kill it without further notice,
        /// so listeners must persist anything unsaved synchronously.
        /// </summary>
        event Action Suspending;
    }
}
