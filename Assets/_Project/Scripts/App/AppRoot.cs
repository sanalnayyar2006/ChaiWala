using System;
using System.IO;
using ChaiWala.App.Scenes;
using ChaiWala.Core.Events;
using ChaiWala.Core.Save;
using ChaiWala.Core.SceneManagement;
using UnityEngine;

namespace ChaiWala.App
{
    /// <summary>
    /// Composition root: creates long-lived services, wires their dependencies and starts the app.
    /// </summary>
    public sealed class AppRoot : IDisposable
    {
        private const string SaveFolderName = "saves";

        private readonly AppConfig _config;
        private readonly AppServices _services;
        private readonly SceneInstallerRunner _sceneInstallerRunner;

        public AppRoot(AppConfig config)
        {
            _config = config != null ? config : throw new ArgumentNullException(nameof(config));
            var saveService = new SaveService(
                new FileSaveStorage(Path.Combine(Application.persistentDataPath, SaveFolderName)),
                new JsonSaveSerializer());
            _services = new AppServices(new SceneLoader(), new EventBus(), saveService);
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
