using System;
using System.IO;
using ChaiWala.App.Scenes;
using ChaiWala.Core.Events;
using ChaiWala.Core.Save;
using ChaiWala.Core.SceneManagement;
using ChaiWala.Core.Settings;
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
            var settingsService = new SettingsService(saveService, _config.SettingsConfig);

            _services = new AppServices(new SceneLoader(), new EventBus(), saveService, settingsService);
            _sceneInstallerRunner = new SceneInstallerRunner(_services);
        }

        public Awaitable StartAsync()
        {
            return _services.SceneLoader.LoadAsync(_config.StartupScene);
        }

        /// <summary>
        /// Called when the app is backgrounded or quitting. Mobile OSes may kill a backgrounded app
        /// without further notice, so pending data is persisted here.
        /// </summary>
        public void HandleAppSuspending()
        {
            try
            {
                _services.SettingsService.Save();
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }
        }

        public void Dispose()
        {
            _sceneInstallerRunner.Dispose();
        }
    }
}
