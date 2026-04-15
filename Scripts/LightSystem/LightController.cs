namespace LightSystem
{
    using Core;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using UnityEngine;

    public class LightController : ICleanUp // по идее надо создать PlanetController/Manager и через него гасить планеты. ѕока что будет делать из более высокого скрипта это вручную.
    {
        private List<LightEmitter> _emitters = new();
        private Color _initialAmbientColor;
        private bool _ambientInitialized;
        private CleanupController _cleanupController;
        private Light _globalLight;

        private CancellationTokenSource _ctsLightEmitters;
        private CancellationTokenSource _ctsLightAmbient;

        public LightController(CleanupController cleanupController)
        {
            _cleanupController = cleanupController;

            _cleanupController.RegisterDisposeSceneChanged(this);
        }

        public void SetGlobalLight(Light globalLight)
        {
            _globalLight = globalLight;
        }

        public void RegisterEmitter(LightEmitter emitter)
        {
            _emitters.Add(emitter);
        }

        public void RemoveEmitter(LightEmitter emitter)
        {
            _emitters.Remove(emitter);
        }

        public async Task FadeAllLightsAsync(float fadeDuration, float targetIntensity)
        {
            await Task.WhenAll(FadeAllEmittersAsync(fadeDuration), FadeAmbientAsync(fadeDuration, targetIntensity));
        }

        public async Task FadeAllEmittersAsync(float fadeDuration)
        {
            _ctsLightEmitters?.Cancel();
            _ctsLightEmitters?.Dispose();
            _ctsLightEmitters = new CancellationTokenSource();

            CancellationToken token = _ctsLightEmitters.Token;

            if (_emitters.Count == 0)
                return;

            LightEmitter[] snapshot = _emitters.ToArray();

            List<Task> fadeTasks = new List<Task>();
            foreach (var emitter in snapshot)
            {
                if (emitter != null)
                {
                    Task safeTask = AdditionalFuncties.SafeIgnoreCancelations(emitter.FadeOutAsync(fadeDuration, token));
                    fadeTasks.Add(safeTask);
                }
            }

            await Task.WhenAll(fadeTasks); // ждЄм, пока все погаснут
        }

        public async Task FadeAmbientAsync(float duration, float targetIntensity)
        {
            InitializeAmbient();

            _ctsLightAmbient?.Cancel();
            _ctsLightAmbient?.Dispose();
            _ctsLightAmbient = new CancellationTokenSource();

            CancellationToken token = _ctsLightAmbient.Token;

            Color startColor = RenderSettings.ambientLight;
            Color targetColor = Color.black;

            float elapsed = 0f;

            try
            {

                while (elapsed < duration)
                {
                    token.ThrowIfCancellationRequested();

                    elapsed += Time.deltaTime;
                    float t = Mathf.Clamp01(elapsed / duration);

                    RenderSettings.ambientLight =
                        Color.Lerp(startColor, targetColor, t);

                    await Task.Yield();
                }
            }
            catch (OperationCanceledException)
            {
                return;
            }

            RenderSettings.ambientLight = targetColor;
            RenderSettings.ambientIntensity = targetIntensity;
        }

        public async Task RiseAllLightsAsync(float riseDuration)
        {
            await Task.WhenAll(
                RiseAllEmittersAsync(riseDuration),
                RiseAmbientAsync(riseDuration)
            );
        }

        public async Task RiseAllEmittersAsync(float riseDuration)
        {
            if (_emitters.Count == 0)
                return;

            _ctsLightEmitters?.Cancel();
            _ctsLightEmitters?.Dispose();
            _ctsLightEmitters = new CancellationTokenSource();

            CancellationToken token = _ctsLightEmitters.Token;

            LightEmitter[] snapshot = _emitters.ToArray();

            List<Task> riseTasks = new();

            foreach (var emitter in snapshot)
            {
                if (emitter != null)
                {
                    Task safeTask =
                        AdditionalFuncties.SafeIgnoreCancelations(
                            emitter.RiseAsync(riseDuration, token));

                    riseTasks.Add(safeTask);
                }
            }

            await Task.WhenAll(riseTasks);
        }

        public async Task RiseAmbientAsync(float duration)
        {
            InitializeAmbient();

            _ctsLightAmbient?.Cancel();
            _ctsLightAmbient?.Dispose();
            _ctsLightAmbient = new CancellationTokenSource();

            CancellationToken token = _ctsLightAmbient.Token;

            Color startColor = RenderSettings.ambientLight;
            Color targetColor = _initialAmbientColor;

            float elapsed = 0f;
            try
            {
                while (elapsed < duration)
                {
                    token.ThrowIfCancellationRequested();

                    elapsed += Time.deltaTime;
                    float t = Mathf.Clamp01(elapsed / duration);

                    RenderSettings.ambientLight =
                        Color.Lerp(startColor, targetColor, t);

                    await Task.Yield();
                }
            }
            catch (OperationCanceledException)
            {
                return;
            }

            RenderSettings.ambientLight = targetColor;
        }

        // ============================= State API ============================= //
        public void ApplyLightState(EnvironmentState state)
        {
            if (state == null)
                return;

            ApplyEmittersInstant(state);
            ApplyAmbientInstant(state);
        }

        public void SetGlobalLightDirection(Transform luminary, Transform target)
        {
            Vector3 direction = (target.position - luminary.position).normalized;
            _globalLight.transform.rotation = Quaternion.LookRotation(direction);
        }

        private void ApplyAmbientInstant(EnvironmentState state)
        {
            InitializeAmbient();

            _ctsLightAmbient?.Cancel();
            _ctsLightAmbient?.Dispose();

            RenderSettings.ambientLight = state.colorAmbientLight;
            RenderSettings.ambientIntensity = state.darkAmbientIntensity;
        }

        private void ApplyEmittersInstant(EnvironmentState state)
        {
            _ctsLightEmitters?.Cancel();
            _ctsLightEmitters?.Dispose();

            if (_emitters.Count == 0)
                return;

            foreach (var emitter in _emitters)
            {
                if (emitter == null)
                    continue;

                emitter.SetInstantIntensity(state.emittersIntensity);
            }
        }

        private void InitializeAmbient()
        {
            if (_ambientInitialized)
                return;

            _initialAmbientColor = RenderSettings.ambientLight;
            _ambientInitialized = true;
        }

        private IEnumerator RunCoroutineAsync(IEnumerator coroutine, TaskCompletionSource<bool> tcs)
        {
            yield return coroutine;
            tcs.SetResult(true);
        }

        public void Dispose()
        {
            _ctsLightEmitters?.Cancel();
            _ctsLightEmitters?.Dispose();

            _ctsLightAmbient?.Cancel();
            _ctsLightAmbient?.Dispose();
        }
    }
}