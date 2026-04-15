namespace Fossium.UI
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;

    [RequireComponent(typeof(UnityEngine.UI.ToggleGroup))]
    public class ToggleGroup<T> : MonoBehaviour where T : Enum
    {
        [SerializeField] private List<ToggleCustom<T>> _toggles;

        public event Action<T> OnToggleSelected;

        private void OnEnable()
        {
            foreach (var toggle in _toggles)
                toggle.OnPressed += HandleTogglePressed;
        }

        public void SyncVisualize(T value)
        {
            foreach (var toggle in _toggles)
                toggle.SetVisualizeToggled(toggle.Value.Equals(value));
        }
         
        private void OnDisable()
        {
            foreach (var toggle in _toggles)
                toggle.OnPressed -= HandleTogglePressed;
        }

        private void HandleTogglePressed(T value)
        {
            SyncVisualize(value);

            OnToggleSelected?.Invoke(value);
        }

        
    }
}