using System;
using ChaiWala.Core.SceneManagement;
using UnityEngine;

namespace ChaiWala.App
{
    /// <summary>
    /// Composition root: creates long-lived services, wires their dependencies and starts the app.
    /// </summary>
    public sealed class AppRoot
    {
        private readonly AppConfig _config;
        private readonly ISceneLoader _sceneLoader;

        public AppRoot(AppConfig config)
        {
            _config = config != null ? config : throw new ArgumentNullException(nameof(config));
            _sceneLoader = new SceneLoader();
        }

        public Awaitable StartAsync()
        {
            return _sceneLoader.LoadAsync(_config.StartupScene);
        }
    }
}
