namespace Fossium.UI
{
    using System;
    using UnityEngine;
    using UnityEngine.UI;

    public class ParameterSlider : MonoBehaviour
    {
        [SerializeField] private Slider _slider;

        public event Action<float> OnValueChanged;
        public float Value => _slider.value;

        public void SetValueWithoutNotify(float value)
        {
            _slider.SetValueWithoutNotify(value);
        }

        public void HandleValueChanged()
        {
            OnValueChanged?.Invoke(_slider.value);
        }
    }
}