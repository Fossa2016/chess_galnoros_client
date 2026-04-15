namespace ClassicChess.Fsm {

    using System.Collections;
    using System.Collections.Generic;
    using UnityEngine;
    using FsmSystem;
    using ClassicChess.ChessLogic;
    using Core.InputSystem;
    using Core;

    public class FsmFigureState : FsmState
    {
        protected internal ChessPiece piece;
        protected internal InputManager inputManager;
        protected internal ChessArbitrator arbitrator;
        protected EventBus.InputEvents inputEvents;

        public FsmFigureState(Fsm fsm, ChessPiece piece, InputManager inputManager, ChessArbitrator arbitrator, EventBus.InputEvents eventBus) : base(fsm)
        {
            this.piece = piece;
            this.inputManager = inputManager;
            this.arbitrator = arbitrator;
            this.inputEvents = eventBus;
        }
    }
}