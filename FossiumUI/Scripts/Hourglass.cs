namespace Fossium.UI
{
    using LocalizationSystem;
    using NotificationSystem.Chess;
    using System.Collections;
    using UnityEngine;
    using Zenject;

    public class Hourglass : MonoBehaviour
    {
        public TextEdit text;

        private int _timeRemained;
        private Coroutine _countdownCoroutine;

        // -1 для бесконечных часиков
        public void Initialize(int waitTime = -1, bool showCountdown = true)
        {
            if (!showCountdown) text.gameObject.SetActive(false);

            if (waitTime == -1) return; 
            _countdownCoroutine = StartCoroutine(SecondCountDown(waitTime, showCountdown));
        }

        private IEnumerator SecondCountDown(int waitTime, bool showCountdown)
        {
            _timeRemained = waitTime;
            while (_timeRemained > 0)
            {
                if (showCountdown)
                {
                    text.SetNotLocalizableText(_timeRemained.ToString());
                }
                _timeRemained--;

                yield return new WaitForSeconds(1f);
            }
            Destroy(gameObject);
        }

        private void OnDestroy()
        {
            if (_countdownCoroutine != null)
            {
                StopCoroutine(_countdownCoroutine);
            }
        }

        public class FactoryHourglass : PlaceholderFactory<Transform, Hourglass> { }
        public class HourglassFactory : IFactory<Transform, Hourglass>
        {
            private readonly DiContainer _container;
            private readonly GameObject _prefab;

            public HourglassFactory(DiContainer container, Hourglass prefab)
            {
                _container = container;
                _prefab = prefab.gameObject;
            }

            public Hourglass Create(Transform parent)
            {
                Hourglass instance = _container.InstantiatePrefabForComponent<Hourglass>(
                    _prefab, parent
                );
                instance.transform.SetParent(parent);
                return instance;
            }
        }
    }
}