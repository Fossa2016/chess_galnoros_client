namespace Fossium.UI
{
    using System;
    using Fossium.Audio;
    using UnityEngine;
    using UnityEngine.UI;
    using Zenject;

    public class ToggleNavigation : MonoBehaviour
    {
        [SerializeField] private GameObject _objForDisable;
        [SerializeField] private Toggle _toggle;

        [Inject] private IPressNavigationToggleSounder _navigationToggleSounder;

        private bool _lastToggleValue;

        public event Action<ToggleNavigation, bool> OnValueChanged;

        private void Awake()
        {
            _lastToggleValue = _toggle.isOn;
        }

        public void ValueChanged()
        {
            if (_toggle.isOn == _lastToggleValue) return;

            _objForDisable.SetActive(_toggle.isOn);

            OnValueChanged?.Invoke(this, _toggle.isOn);

            _navigationToggleSounder.PlaySoundPressNavigationToggle();

            _lastToggleValue = _toggle.isOn;
        }

        public void HandleVision(bool value)
        {
            _toggle.SetIsOnWithoutNotify(value);

            _objForDisable.SetActive(value);

            _lastToggleValue = value;
        }
    }
}