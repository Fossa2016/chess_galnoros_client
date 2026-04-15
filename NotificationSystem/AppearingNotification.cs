namespace NotificationSystem
{
    using LocalizationSystem;
    using System.Collections;
    using UnityEngine;
    using UnityEngine.UI;
    using Zenject;
    using NotificationSystem;
    using Core;

    public class AppearingNotification : AppearingText
    {
        public enum TYPE_NOTIFICATION { Success, Warning, Failure, Specified };

        [SerializeField] protected Image background;

        [SerializeField] protected TextEdit text;

        private float _timeRisingFading = 0.5f; // 0.5 секунда 
        private Transform _parentTransform;

        public class FactoryAppearNotif : PlaceholderFactory<Transform, AppearingNotification> { }
        public class AppearNotifFactory : IFactory<Transform, AppearingNotification>
        {
            private readonly DiContainer _container;
            private readonly GameObject _prefab;

            // ѕринимай AppearingNotification, а не GameObject!
            public AppearNotifFactory(DiContainer container, AppearingNotification prefab)
            {
                _container = container;
                _prefab = prefab.gameObject;
            }

            public AppearingNotification Create(Transform parent)
            {
                var instance = _container.InstantiatePrefabForComponent<AppearingNotification>(
                    _prefab,
                    parent
                );
                instance.SetParent(parent);
                return instance;
            }
        }

        public void SetParent(Transform parentTransform)
        {
            _parentTransform = parentTransform;
        }
        [Inject]
        public void Construct()
        {

        }

        public void SetProperlyPositionAndType(string keyLocalization,
                                               TYPE_NOTIFICATION typeNotification,
                                               float liveTime,
                                               bool shouldBeOnlyOneTextInGroup,
                                               bool shouldBeSpecifyControlPositionTextInGroup = false)
        {
            switch (typeNotification)
            {
                case TYPE_NOTIFICATION.Success:
                    text.SetTextColour(Color.green);
                    break;

                case TYPE_NOTIFICATION.Warning:
                    text.SetTextColour(Color.yellow);
                    break;

                case TYPE_NOTIFICATION.Failure:
                    text.SetTextColour(Color.red);
                    break;

                case TYPE_NOTIFICATION.Specified:
                    break;
            }
            StartCoroutine(StartRisingOrFadingNotification(true));
            text.Text = keyLocalization;

            // ƒополнительные настройки (необ€зательно)
            transform.localPosition = Vector3.zero; // ќбнул€ем локальную позицию
            transform.localRotation = Quaternion.identity; // ќбнул€ем локальный поворот

            if (!shouldBeOnlyOneTextInGroup) // если должно быть больше одного дочернего спрайта у заданного transformParent
            {
                if (!shouldBeSpecifyControlPositionTextInGroup)
                {
                    Canvas.ForceUpdateCanvases();
                    LayoutRebuilder.ForceRebuildLayoutImmediate(transform);
                    float size = transform.rect.height;

                    float height = size;

                    BiasAllAnotherAppearingTextInGroupDown(height, _parentTransform);
                }
                else // дл€ специфического контрол€ позиции текстов в группе тут пока что ничего не делаем, логику определ€ет управление свыше
                {

                }
            }
            else
            {
                foreach (Transform transformChildSprite in _parentTransform)
                {
                    if (transformChildSprite != transform)
                    {
                        Destroy(transformChildSprite.gameObject);
                    }
                }
            }
            if (liveTime != -1f)
            {
                StartCoroutine(StartDisappearingMessageTimer(liveTime - _timeRisingFading));
            }
        }

        public void StartFadeNotification()
        {
            StartCoroutine(StartRisingOrFadingNotification(false));
        }

        protected override void BiasAllAnotherAppearingTextInGroupDown(float height, Transform transformParent)
        {
            int currentNumberOfChild = 0;
            if (transformParent.childCount > 1)
            {
                foreach (RectTransform childTransform in transformParent)
                {
                    currentNumberOfChild++;
                    if (currentNumberOfChild == transformParent.childCount) // по сути пропускаем псоледний дочерний элемент в группе, ибо это как раз тот, который мы только что заспавнили. ќпускаем все относительно его.
                    {
                        return;
                    }
                    childTransform.localPosition = new Vector3(childTransform.localPosition.x, childTransform.localPosition.y - (height / 2 + childTransform.rect.height / 2) * childTransform.localScale.y, 0);
                }
            }
        }


        protected override IEnumerator StartDisappearingMessageTimer(float timeTimer)
        {
            yield return new WaitForSecondsRealtime(timeTimer);
            StartCoroutine(StartRisingOrFadingNotification(false));
        }



        private IEnumerator StartRisingOrFadingNotification(bool isRising)
        {
            float alpha = isRising ? 0f : 1f;
            float tickTimeAndAdditionalAlpha = 1f / (_timeRisingFading / Time.fixedDeltaTime);
            background.color = new Color(
                                background.color.r,
                                background.color.g,
                                background.color.b,
                                alpha
                                );

            text.SetTextColour(new Color(
                                text.GetTextColour().r,
                                text.GetTextColour().g,
                                text.GetTextColour().b,
                                alpha
                                ));

            Color colorAlphaBackground;
            Color colorAlphaText;
            while (true)
            {
                yield return new WaitForSecondsRealtime(Time.fixedDeltaTime);
                alpha += isRising ? tickTimeAndAdditionalAlpha : -tickTimeAndAdditionalAlpha;

                colorAlphaBackground = new Color(
                                    background.color.r,
                                    background.color.g,
                                    background.color.b,
                                    alpha
                                 );
                colorAlphaText = new Color(
                                    text.GetTextColour().r,
                                    text.GetTextColour().g,
                                    text.GetTextColour().b,
                                    alpha
                                 );



                if (isRising)
                {
                    if (alpha > 1f)
                    {
                        alpha = 1f;

                        colorAlphaBackground = new Color(
                        background.color.r,
                        background.color.g,
                        background.color.b,
                        alpha
                     );
                        colorAlphaText = new Color(
                                            text.GetTextColour().r,
                                            text.GetTextColour().g,
                                            text.GetTextColour().b,
                                            alpha
                                         );
                        break;
                    }
                }
                else
                {
                    if (alpha < 0f)
                    {
                        Destroy(gameObject);
                        break;
                    }
                }

                background.color = colorAlphaBackground;
                text.SetTextColour(colorAlphaText);
            }

            if (isRising)
            {
                alpha = 1f;

                colorAlphaBackground = new Color(
                                    background.color.r,
                                    background.color.g,
                                    background.color.b,
                                    alpha
                                    );
                colorAlphaText = new Color(
                                    text.GetTextColour().r,
                                    text.GetTextColour().g,
                                    text.GetTextColour().b,
                                    alpha
                                    );
                background.color = colorAlphaBackground;
                text.SetTextColour(colorAlphaText);
            }
            else
            {
                Destroy(gameObject);
            }

        }

        private void OnDestroy()
        {
            StopAllCoroutines();
        }

    }
}