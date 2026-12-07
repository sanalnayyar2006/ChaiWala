using System;
using ChaiWala.Core.Events;
using ChaiWala.Core.SceneManagement;

namespace ChaiWala.App
{
    /// <summary>Long-lived services created by <see cref="AppRoot"/> and handed to scene installers.</summary>
    public sealed class AppServices
    {
        public AppServices(ISceneLoader sceneLoader, IEventBus eventBus)
        {
            SceneLoader = sceneLoader ?? throw new ArgumentNullException(nameof(sceneLoader));
            EventBus = eventBus ?? throw new ArgumentNullException(nameof(eventBus));
        }

        public ISceneLoader SceneLoader { get; }

        public IEventBus EventBus { get; }
    }
}
