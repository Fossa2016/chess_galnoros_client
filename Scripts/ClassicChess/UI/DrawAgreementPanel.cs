namespace ClassicChess.UI
{
    using Chess.UI;
    using LocalizationSystem;
    using UnityEngine;
    using Zenject;

    public class DrawAgreementPanel : BaseCreatingPanel
    {
        public class FactoryDrawAgreementPanel : PlaceholderFactory<Transform, DrawAgreementPanel> { }

        public class DrawAgreementPanelFactory : IFactory<Transform, DrawAgreementPanel>
        {
            private readonly DiContainer _container;
            private readonly GameObject _prefab;

            public DrawAgreementPanelFactory(DiContainer container, DrawAgreementPanel prefab)
            {
                _container = container;
                _prefab = prefab.gameObject;
            }

            public DrawAgreementPanel Create(Transform parent)
            {
                return _container.InstantiatePrefabForComponent<DrawAgreementPanel>(_prefab, parent);
            }
        }

        [Inject] private EventBus.MatchEvents _matchEvents;

        public void AcceptDraw()
        {
            Destroy(gameObject);
            _matchEvents.OnDrawAgreementResult?.Invoke(true);
        }
        public void RefuseDraw()
        {
            Destroy(gameObject);
            _matchEvents.OnDrawAgreementResult?.Invoke(false);
        }
    }
}