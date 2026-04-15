namespace Fossium.UI
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.UI;
    using UnityEngine.UIElements;

    //public class TabGroup : MonoBehaviour
    //{
    //    [SerializeField] private List<TabToggle> _tabs;
    //    public event Action<int> OnTabSelected;

    //    private void OnEnable()
    //    {
    //        foreach (var tab in _tabs)
    //            tab.OnPressed += HandleTogglePressed;
    //    }
    //    public void SyncVisual(int index)
    //    {
    //        for (int i = 0; i < _tabs.Count; i++)
    //            _tabs[i].SetIsOnWithoutNotify(i == index);
    //    }

    //    private void OnDisable()
    //    {
    //        foreach (var tab in _tabs)
    //            tab.OnPressed -= HandleTogglePressed;
    //    }



    //    private void HandleTogglePressed(bool value)
    //    {
    //        SyncVisual(value);

    //        OnTabSelected?.Invoke(value);
    //    }
    //}
}