namespace Chess.UI
{
    using UnityEngine;
    using Zenject;

    public class ChessVisualInstaller : MonoInstaller
    {
        [SerializeField] private VisualWaitEnemyTurn _visualWaitEnemyTurnPrefab;

        public override void InstallBindings()
        {
            Container.Bind<VisualWaitEnemyTurn>()
                .FromInstance(_visualWaitEnemyTurnPrefab)
                .AsSingle();

            Container.BindFactory<Transform, VisualWaitEnemyTurn, VisualWaitEnemyTurn.FactoryVisualWaitEnemyTurn>()
                .FromFactory<VisualWaitEnemyTurn.VisualWaitEnemyTurnFactory>();

            Container.Bind<ChessUICreator>().AsSingle();
        }
    }
}