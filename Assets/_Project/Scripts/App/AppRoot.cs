using System;
using ChaiWala.App.Scenes;
using ChaiWala.Core.Events;
using ChaiWala.Core.SceneManagement;
using UnityEngine;

namespace ChaiWala.App
{
    /// <summary>
    /// Composition root: creates long-lived services, wires their dependencies and starts the app.
    /// </summary>
    public sealed class AppRoot : IDisposable
    {
        private readonly AppConfig _config;
        private readonly AppServices _services;
        private readonly SceneInstallerRunner _sceneInstallerRunner;

        public AppRoot(AppConfig config)
        {
            _config = config != null ? config : throw new ArgumentNullException(nameof(config));
            _services = new AppServices(new SceneLoader(), new EventBus());
            _sceneInstallerRunner = new SceneInstallerRunner(_services);
        }

        public Awaitable StartAsync()
        {
            return _services.SceneLoader.LoadAsync(_config.StartupScene);
        }

        public void Dispose()
        {
            _sceneInstallerRunner.Dispose();
        }
    }
}
