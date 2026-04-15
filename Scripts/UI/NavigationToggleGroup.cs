namespace Chess.UI
{
    using Fossium.UI;
    using System;
    using System.Collections.Generic;
    using UnityEngine;

    [RequireComponent(typeof(UnityEngine.UI.ToggleGroup))]
    public class NavigationToggleGroup : MonoBehaviour
    {
        [SerializeField] private List<ToggleNavigation> _toggles;

        public event Action<int> OnNavigationStateChanged; // int - индекс тумблера в рамках группы тумблеров навигации

        private void Awake()
        {
            foreach (ToggleNavigation toggle in _toggles)
            {
                toggle.OnValueChanged += HandleNavigationStateChanged;
            }
        }

        public void SyncNavigationVision(int indexOnToggle)
        {
            for (int i = 0; i < _toggles.Count; i++)
            {
                if (indexOnToggle == i) _toggles[i].HandleVision(true);
                else _toggles[i].HandleVision(false);
            }
        }

        private void HandleNavigationStateChanged(ToggleNavigation toggle, bool value)
        {
            if (!value) return; // игнорируем отжатие, реагируем только на вжатие. Хотя по идее мы отжать не можем, бо у нас дальше в Press идёт только если isOn = true и _lastOn = false;

            OnNavigationStateChanged?.Invoke(_toggles.IndexOf(toggle));

            foreach (ToggleNavigation toggleNav in _toggles)
            {
                if (toggle == toggleNav) continue;
                toggleNav.HandleVision(false);
            }
        }

        private void OnDestroy()
        {
            foreach (ToggleNavigation toggle in _toggles)
            {
                toggle.OnValueChanged -= HandleNavigationStateChanged;
            }
        }
    }
}