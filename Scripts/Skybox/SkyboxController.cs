namespace SkyboxSystem
{
    using Core;
    using System;
    using System.Threading;
    using System.Threading.Tasks;
    using UnityEngine;

    public class SkyboxController : ICleanUp
    {
        public enum Skyboxed { Space, SunSet, CloudSky }

        private float _initialExposure = 1f;
        private float _currentExposure;
        private bool _isInitialized;
        private CancellationTokenSource _cts;
        private CleanupController _cleanupController;
        private SkyboxConfig _config;

        public SkyboxController(
            CleanupController cleanupController,
            SkyboxConfig config)
        {
            _cleanupController = cleanupController;
            _config = config;

            _cleanupController.RegisterDisposeSceneChanged(this);
        }

        private void Initialize() // сохраняем начальное состояние skybox.
        {
            if (_isInitialized)
                return;

            Material skybox = RenderSettings.skybox;
            if (skybox != null)
            {
                _initialExposure = skybox.GetFloat("_Exposure");
                _isInitialized = true;
            }
        }

        public async Task FadeSkyboxAsync(float duration, float targetExposure)
        {
            Material skybox = RenderSettings.skybox;
            if (skybox == null || duration <= 0f)
                return;

            _cts?.Cancel();
            _cts?.Dispose();

            _cts = new();

            //Initialize();

            float startExposure = skybox.GetFloat("_Exposure");
            float elapsed = 0f;

            float exposure = startExposure;

            try
            {
                while (elapsed < duration)
                {
                    _cts.Token.ThrowIfCancellationRequested();

                    elapsed += Time.deltaTime;
                    float t = Mathf.Clamp01(elapsed / duration);

                    exposure = Mathf.Lerp(startExposure, targetExposure, t);
                    skybox.SetFloat("_Exposure", exposure);

                    DynamicGI.UpdateEnvironment();
                    await Task.Yield();
                }

                skybox.SetFloat("_Exposure", targetExposure);
            }
            catch (OperationCanceledException) { }
            finally
            {
                DynamicGI.UpdateEnvironment();
                _currentExposure = exposure;
            }
        }

        public async Task RiseSkyboxAsync(float duration)
        {
            Material skybox = RenderSettings.skybox;

            //Debug.Log(skybox);
            if (skybox == null || duration <= 0f)
                return;

            _cts?.Cancel();
            _cts?.Dispose();

            _cts = new();

            //Initialize();

            float startExposure = skybox.GetFloat("_Exposure");
            float targetExposure = _initialExposure;

            float elapsed = 0f;

            float exposure = startExposure;

            try
            {
                while (elapsed < duration)
                {
                    _cts.Token.ThrowIfCancellationRequested();

                    elapsed += Time.deltaTime;
                    float t = Mathf.Clamp01(elapsed / duration);

                    exposure = Mathf.Lerp(startExposure, targetExposure, t);
                    skybox.SetFloat("_Exposure", exposure);

                    DynamicGI.UpdateEnvironment();
                    await Task.Yield();
                }

                skybox.SetFloat("_Exposure", targetExposure);
            }
            catch (OperationCanceledException) { }
            finally
            {
                DynamicGI.UpdateEnvironment();
                _currentExposure = exposure;
            }
        }

        public void SetSkybox(Skyboxed type)
        {
            Material mat = _config.Get(type);

            if (mat == null) return;

            mat.SetFloat("_Exposure", _currentExposure);

            RenderSettings.skybox = mat;
            DynamicGI.UpdateEnvironment();

            _isInitialized = false; // чтобы exposure пересохранился
            //Initialize();
        }

        public void SetSkyBoxBrightness(float brightness)
        {
            Material skybox = RenderSettings.skybox;

            if (skybox == null)
                return;

            _cts?.Cancel();
            _cts?.Dispose();

            //Initialize();

            skybox.SetFloat("_Exposure", brightness);
            DynamicGI.UpdateEnvironment();
        }

        public void Dispose()
        {
            _cts?.Cancel();
            _cts?.Dispose();
        }
    }
}