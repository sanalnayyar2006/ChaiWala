using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ChaiWala.App.Scenes
{
    /// <summary>Runs every <see cref="ISceneInstaller"/> on the root objects of each newly loaded scene.</summary>
    public sealed class SceneInstallerRunner : IDisposable
    {
        private readonly AppServices _services;
        private bool _disposed;

        public SceneInstallerRunner(AppServices services)
        {
            _services = services ?? throw new ArgumentNullException(nameof(services));
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            SceneManager.sceneLoaded -= OnSceneLoaded;
            _disposed = true;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            foreach (var root in scene.GetRootGameObjects())
            {
                foreach (var installer in root.GetComponents<ISceneInstaller>())
                {
                    try
                    {
                        installer.Install(_services);
                    }
                    catch (Exception exception)
                    {
                        Debug.LogException(exception, installer as UnityEngine.Object);
                    }
                }
            }
        }
    }
}
