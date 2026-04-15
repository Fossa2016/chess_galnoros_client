namespace ClassicChess.Fsm
{
    using UnityEngine;
    using FsmSystem;
    using System.Collections.Generic;
    using ClassicChess.ChessLogic;
    using Core.InputSystem;
    using Core;
    using System.Text.RegularExpressions;

    public class FsmFigureTaken : FsmFigureState
    {


        public FsmFigureTaken(Fsm fsm, ChessPiece piece, InputManager inputManager, ChessArbitrator arbitrator, EventBus.InputEvents inputEvents) : base(fsm, piece, inputManager, arbitrator, inputEvents)
        {

        }

        public override void Enter(Dictionary<string, object> initialConditionsEntering)
        {
            Logg.Log("Вошли в FsmFigureTaken " + piece.Color + " " + piece.Type);

            piece.CurrentCell.RemovePiece();

            // Спрятать визуал убитой фигуры
            piece.View.gameObject.SetActive(false);


        }
        public override void Exit()
        {

        }

    }
}
