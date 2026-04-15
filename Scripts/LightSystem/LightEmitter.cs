namespace LightSystem
{
    using System;
    using System.Collections;
    using System.Threading;
    using System.Threading.Tasks;
    using UnityEngine;
    using Zenject;
    using Core;
    using Unity.VisualScripting.Antlr3.Runtime;

    public class LightEmitter : MonoBehaviour
    {
        [SerializeField] private float _maxBrightness = -1f; // по идее значение максимальной яркости, которое у эмитера при старте сцены. Чтобы знать, до какого значения увеличивать.

        private LightController _lightController;
        private Light _lightSource;

        [Inject]
        public void Construct(LightController controller)
        {
            _lightController = controller;
        }

        private void Start()
        {

        }

        private void Awake()
        {
            if (_lightSource == null)
                _lightSource = GetComponent<Light>();
            if (_maxBrightness == -1f)
            {
                _maxBrightness = _lightSource.intensity;
            }
            _lightController.RegisterEmitter(this);
        }

        public async Task FadeOutAsync(float duration, CancellationToken token)
        {
            if (_lightSource == null || duration <= 0f)
            {
                if (_lightSource != null)
                    _lightSource.intensity = 0f;
                return;
            }

            //if (_isFading)
            //    return; // уже гаснет

            //_isFading = true;

            float startIntensity = _lightSource.intensity;
            float elapsed = 0f;

            IEnumerator FadeCoroutine()
            {
                while (elapsed < duration)
                {
                    token.ThrowIfCancellationRequested();

                    if (_lightSource == null)
                        break;

                    elapsed += Time.deltaTime;
                    float t = Mathf.Clamp01(elapsed / duration);
                    _lightSource.intensity = Mathf.Lerp(startIntensity, 0f, t);
                    yield return null; // аналог yield return null
                }

                yield break;
            }

            CoroutineExtensions.CoroutineHandle coroutineHandle = FadeCoroutine().AsTask(this, token);
            try
            {
                await coroutineHandle.Task;
                if (_lightSource != null)
                    _lightSource.intensity = 0f;
            }
            finally
            {
                //_isFading = false;
            }

        }

        public async Task RiseAsync(float duration, CancellationToken token)
        {
            if (_lightSource == null || duration <= 0f)
            {
                if (_lightSource != null)
                    _lightSource.intensity = _maxBrightness;
                return;
            }

            //if (_isFading)
            //    return;

            //_isFading = true;

            float startIntensity = _lightSource.intensity;
            float elapsed = 0f;

            IEnumerator RiseCoroutine()
            {
                while (elapsed < duration)
                {
                    token.ThrowIfCancellationRequested();

                    if (_lightSource == null)
                        break;

                    elapsed += Time.deltaTime;
                    float t = Mathf.Clamp01(elapsed / duration);

                    _lightSource.intensity =
                        Mathf.Lerp(startIntensity, _maxBrightness, t);

                    yield return null;
                }
            }

            var handle = RiseCoroutine().AsTask(this, token);

            try
            {
                await handle.Task;

                if (_lightSource != null)
                    _lightSource.intensity = _maxBrightness;
            }
            finally
            {
                //_isFading = false;
            }
        }

        public void SetInstantIntensity(float value)
        {
            if (_lightSource == null)
                return;

            //_isFading = false;

            _lightSource.intensity = value == -1f ? _maxBrightness : value;
        }

        private void OnDestroy()
        {            
            _lightController.RemoveEmitter(this);
        }

    }
}