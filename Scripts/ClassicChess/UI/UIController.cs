namespace ClassicChess.UI
{
	using Core;
    using ClassicChess.ChessLogic;
    using Core.InputSystem;

    public class UIController : ICleanUp
	{
		private CleanupController _cleanupController;
        private TransformPawnPanel.Factory _panelFactory;
        private BoardState _boardState;
        private InputManager _inputManager;

		public UIController(CleanupController cleanupController, TransformPawnPanel.Factory panelFactory, BoardState boardState, InputManager inputManager)
        {
            _inputManager = inputManager;
            _cleanupController = cleanupController;
            _panelFactory = panelFactory;
            _boardState = boardState;

            _boardState.OnPawnShouldBeTransformed += CreateTransformPawnPanel;

            _cleanupController.RegisterDisposeSceneChanged(this);
		}

		public void CreateTransformPawnPanel(PawnPiece pawn)
		{
            _inputManager.SetIgnoreClickableStuff(true);

            TransformPawnPanel panel = _panelFactory.Create(pawn);
        }

		public void Dispose()
		{
            _boardState.OnPawnShouldBeTransformed -= CreateTransformPawnPanel;
        }
	}
}