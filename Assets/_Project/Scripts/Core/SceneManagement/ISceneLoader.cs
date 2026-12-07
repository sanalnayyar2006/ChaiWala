using UnityEngine;

namespace ChaiWala.Core.SceneManagement
{
    public interface ISceneLoader
    {
        bool IsLoading { get; }

        /// <summary>Replaces all open scenes with the given scene.</summary>
        Awaitable LoadAsync(SceneDefinition scene);
    }
}
