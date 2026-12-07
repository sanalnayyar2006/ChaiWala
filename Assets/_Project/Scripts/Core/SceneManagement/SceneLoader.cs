using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ChaiWala.Core.SceneManagement
{
    public sealed class SceneLoader : ISceneLoader
    {
        public bool IsLoading { get; private set; }

        public async Awaitable LoadAsync(SceneDefinition scene)
        {
            Validate(scene);

            IsLoading = true;
            try
            {
                var operation = SceneManager.LoadSceneAsync(scene.SceneName, LoadSceneMode.Single);
                if (operation == null)
                {
                    throw new InvalidOperationException($"Unity refused to load scene '{scene.SceneName}'.");
                }

                await operation;
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void Validate(SceneDefinition scene)
        {
            if (scene == null)
            {
                throw new ArgumentNullException(nameof(scene));
            }

            if (!scene.IsAssigned)
            {
                throw new ArgumentException($"Scene definition '{scene.name}' has no scene assigned.", nameof(scene));
            }

            if (IsLoading)
            {
                throw new InvalidOperationException(
                    $"Cannot load '{scene.SceneName}' while another scene load is in progress.");
            }

            if (!Application.CanStreamedLevelBeLoaded(scene.SceneName))
            {
                throw new InvalidOperationException(
                    $"Scene '{scene.SceneName}' is not in the build profile scene list.");
            }
        }
    }
}
