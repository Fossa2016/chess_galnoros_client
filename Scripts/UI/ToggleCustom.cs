namespace Fossium.UI
{
    using Core;
    using Fossium.Audio;
    using System;
    using UnityEngine;
    using UnityEngine.UI;
    using Zenject;

    public class ToggleCustom<T> : MonoBehaviour where T : Enum
    {
        [SerializeField] protected Toggle toggle;
        [SerializeField] private T value;

        [Inject] private IPressCustomToggleSounder _customToggleSounder;

        private bool _lastToggleValue;

        public T Value => value;
        public event Action<T> OnPressed;

        private void Awake()
        {
            _lastToggleValue = toggle.isOn;
        }

        public virtual void Press()
        {
            if (!toggle.isOn) return;

            if (toggle.isOn == _lastToggleValue) return;

            _customToggleSounder.PlaySoundPressCustomToggle();

            if (toggle.isOn) OnPressed?.Invoke(value);

            _lastToggleValue = true;
        }

        public virtual void SetVisualizeToggled(bool isActive)
        {
            toggle.SetIsOnWithoutNotify(isActive);

            _lastToggleValue = toggle.isOn;
        }
    }
}