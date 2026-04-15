namespace Fossium.FossiumAuth
{
    using Core;
    using UnityEngine;
    using UnityEngine.UI;

    public class PanelAuth : MonoBehaviour
    {
        protected bool bRememberMe = true;

        [SerializeField] private VerticalLayoutGroup _backgroundsLayoutGroup;
        [SerializeField] private Toggle _toggleRememberMe;


        private void Awake()
        {
            AdditionalFunctions.RefreshLayoutForGroups(this, _backgroundsLayoutGroup); // а тут не работает
        }

        private void OnEnable()
        {
            AdditionalFunctions.RefreshLayoutForGroups(this, _backgroundsLayoutGroup);
            Canvas.ForceUpdateCanvases();
            AdditionalFunctions.RefreshLayoutForGroups(this, _backgroundsLayoutGroup);
        }


        private void Start()
        {
            Canvas.ForceUpdateCanvases();
        }

        public void OnRememberMeSet()
        {
            bRememberMe = _toggleRememberMe.isOn;
        }
    }
}