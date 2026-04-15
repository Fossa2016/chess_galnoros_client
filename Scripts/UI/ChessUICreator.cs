namespace Chess.UI
{
    using Core;
    using Fossium.UI;
    using UnityEngine;
    using static VisualWaitEnemyTurn;

    public class ChessUICreator
    {
        private readonly FactoryVisualWaitEnemyTurn _enemyWaitTurnVisualFactory;

        public ChessUICreator(FactoryVisualWaitEnemyTurn enemyWaitTurnVisualFactory)
        {
            _enemyWaitTurnVisualFactory = enemyWaitTurnVisualFactory;
        }

        public VisualWaitEnemyTurn CreateVisualWaitEnemyTurn(Transform parent, int waitTime, bool showCountdown = true)
        {
            VisualWaitEnemyTurn visualWaitEnemyTurn = _enemyWaitTurnVisualFactory.Create(parent);
            visualWaitEnemyTurn.Initialize(waitTime, showCountdown);
            return visualWaitEnemyTurn;
        }
    }
}