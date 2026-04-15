namespace Fossium.FossiumAuth
{
    using UnityEngine;
    using Zenject;

    public class PanelGeneralAuth : MonoBehaviour
    {
        // Фабрика Zenject
        public class FactoryAuthPanel : PlaceholderFactory<PanelGeneralAuth> { }



        public void ClosePanelAuth()
        {
            Destroy(gameObject);
        }

        private void OnDestroy()
        {
        }
    }
}