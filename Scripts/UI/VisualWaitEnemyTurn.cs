namespace Chess.UI
{
    using Fossium.UI;
    using UnityEngine;
    using Zenject;

    public class VisualWaitEnemyTurn : MonoBehaviour
    {
        public class FactoryVisualWaitEnemyTurn : PlaceholderFactory<Transform, VisualWaitEnemyTurn> { }
        public class VisualWaitEnemyTurnFactory : IFactory<Transform, VisualWaitEnemyTurn>
        {
            private readonly DiContainer _container;
            private readonly GameObject _prefab;

            public VisualWaitEnemyTurnFactory(DiContainer container, VisualWaitEnemyTurn prefab)
            {
                _container = container;
                _prefab = prefab.gameObject;
            }

            public VisualWaitEnemyTurn Create(Transform parent)
            {
                VisualWaitEnemyTurn instance = _container.InstantiatePrefabForComponent<VisualWaitEnemyTurn>(
                    _prefab, parent
                );
                instance.transform.SetParent(parent);
                return instance;
            }
        }

        [SerializeField] private Hourglass _hourgalss;

        public void Initialize(int waitTime = -1, bool showCountdown = false)
        {
            _hourgalss.Initialize(waitTime, showCountdown);
        }
    }
}