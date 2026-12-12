using System;
using UnityEngine;

namespace ChaiWala.App
{
    /// <summary>
    /// Unity entry point. Lives in the Bootstrap scene (build index 0) and only owns the app lifecycle.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class Bootstrapper : MonoBehaviour
    {
        [SerializeField] private AppConfig _config;

        private AppRoot _appRoot;

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
            _appRoot = new AppRoot(_config, transform);
        }

        private async void Start()
        {
            try
            {
                await _appRoot.StartAsync();
            }
            catch (Exception exception)
            {
                Debug.LogException(exception, this);
            }
        }

        private void Update()
        {
            _appRoot?.Tick(Time.deltaTime);
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused)
            {
                _appRoot?.HandleAppSuspending();
            }
            else
            {
                _appRoot?.HandleAppResumed();
            }
        }

        private void OnApplicationQuit()
        {
            _appRoot?.HandleAppSuspending();
        }

        private void OnDestroy()
        {
            _appRoot?.Dispose();
        }
    }
}
