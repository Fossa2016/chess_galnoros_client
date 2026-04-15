namespace LocalizationSystem
{
    using TMPro;
    using UnityEngine;
    using Zenject;

    public class TextEdit : MonoBehaviour
    {
        public string baseLocalizationKey = "";
        public string additionalLocalizationKey = "";
        public string notLocalizableText = "";

        [SerializeField]
        private TextMeshProUGUI _textComponent;

        private LocalizationController _localizationController;

        [Inject]
        public void Construct(LocalizationController localizationController)
        {
            _localizationController = localizationController;
        }

        private void Start()
        {
            _localizationController.Register(this);
            UpdateText();
        }

        public string Text
        {
            get { return _textComponent.text; }
            set
            {
                additionalLocalizationKey = value;

                string baseText = _localizationController.GetText(baseLocalizationKey);

                if (string.IsNullOrEmpty(baseText))
                {
                    _textComponent.text = _localizationController.GetText(value);
                }
                else
                {
                    string settingValue = _localizationController.GetText(value);

                    if (!string.IsNullOrEmpty(settingValue))
                        _textComponent.text = baseText + " " + settingValue;
                    else
                        _textComponent.text = baseText;
                }
            }
        }

        public void UpdateText()
        {
            Text = additionalLocalizationKey;

            if (!string.IsNullOrEmpty(notLocalizableText))
            {
                if (!string.IsNullOrEmpty(additionalLocalizationKey) ||
                    !string.IsNullOrEmpty(baseLocalizationKey))
                {
                    _textComponent.text += " " + notLocalizableText;
                }
                else
                {
                    _textComponent.text += notLocalizableText;
                }
            }
        }

        public void SetNotLocalizableText(string text)
        {
            notLocalizableText = text;
            UpdateText();
        }

        public void SetBaseText(string text)
        {
            baseLocalizationKey = text;
            UpdateText();
        }

        public void SetTextColour(Color color)
        {
            _textComponent.color = color;            
        }
        public Color GetTextColour()
        {
            return _textComponent.color;            
        }

        public void SetTextColourGradient(Color topLeft, Color topRight, Color bottomLeft, Color bottomRight)
        {
            _textComponent.enableVertexGradient = true;
            _textComponent.colorGradient = new VertexGradient(topLeft, topRight, bottomLeft, bottomRight);
        }

        private void OnDestroy()
        {
            if (_localizationController != null)
                _localizationController.Unregister(this);
        }
    }
}