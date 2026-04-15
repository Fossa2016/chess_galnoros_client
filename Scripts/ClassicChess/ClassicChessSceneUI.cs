namespace ClassicChess.UI
{
    using Chess.UI;
    using ClassicChess.ChessLogic;
    using Core.InputSystem;
    using Fossium.UI;
    using System.Collections.Generic;
    using UnityEngine;
    using Zenject;

    public class ClassicChessSceneUI : MonoBehaviour
    {
        [SerializeField] private Transform _tVisualWaitEnemyTurnPlace;

        [Inject] private MatchMenuPanel.FactoryMatchMainMenu _menuPanelFactory;
        [Inject] private DrawAgreementPanel.FactoryDrawAgreementPanel _drawAgreementPanelFactory;
        [Inject] private ClassicChessScene _classicChessScene;
        [Inject] private EventBus.MatchEvents _matchEvents;
        [Inject] private SettingsPanel.FactorySettingsPanel _factorySettingsPanel;
        [Inject] private InputManager _inputManager;
        [Inject] private ChessUICreator _chessUICreator;

        private SettingsPanel _settingsPanel;
        private MatchMenuPanel _menuPanel;
        private DrawAgreementPanel _drawAgreementPanel;
        private VisualWaitEnemyTurn _visualWaitEnemyTurn;
        private List<BaseCreatingPanel> _openedPanels = new();

        private void Awake()
        {
            _matchEvents.OnDrawRequested += ShowDrawAgreementPanel; 
            _classicChessScene.OnMatchFinished += SetFriendlyMenuView;
            _classicChessScene.OnUserTurn += HandleUserTurn;
            _classicChessScene.OnEnemyTurn += HandleEnemyTurn;
        }

        private void ShowMenuPanelClick()
        {
            if (_menuPanel != null)
            {
                _menuPanel.OnClickSettingsButton -= ShowSettingsPanel;
                Destroy(_menuPanel.gameObject);
                _menuPanel = null;
            }
            else
            {
                _menuPanel = _menuPanelFactory.Create(transform, _classicChessScene.MatchFinished || !_classicChessScene.EnemyHasCome);
                _menuPanel.OnClickSettingsButton += ShowSettingsPanel;
                _menuPanel.OnCreate += HandleInputState;
                _menuPanel.OnClose += HandleInputState;
            }
        }

        private void ShowSettingsPanel()
        {
            if (_settingsPanel != null)
            {
                Destroy(_settingsPanel.gameObject);

                _settingsPanel = null;
            }

            _settingsPanel = _factorySettingsPanel.Create(transform); // просто с ума сойти, чем мы занимаемся. По идее панелька эта просто должна маршрутизировать в
            // UI-контроллер запросы на создание и уже он, зная все места и трансформы, имея ссылки на фабрики нужные, чего-то спавнил. При надобности маршрутизировал далее в логику.
            
            _settingsPanel.OnCreate += HandleInputState;
            _settingsPanel.OnClose += HandleInputState;
        }

        private void ShowDrawAgreementPanel()
        {
            if (_drawAgreementPanel != null)
            {
                Destroy(_drawAgreementPanel.gameObject);
                _drawAgreementPanel = null;
            }
            else
            {
                _drawAgreementPanel = _drawAgreementPanelFactory.Create(transform);
                _drawAgreementPanel.OnCreate += HandleInputState;
                _drawAgreementPanel.OnClose += HandleInputState;
            }

        }

        private void SetFriendlyMenuView()
        {
            if (_menuPanel != null)
            {
                _menuPanel.SetFriendlyMenuView();
            }
        }

        private void HandleUserTurn()
        {
            if (_visualWaitEnemyTurn != null)
            {
                Destroy(_visualWaitEnemyTurn.gameObject);
                _visualWaitEnemyTurn = null;
            }
        }

        private void HandleEnemyTurn()
        {
            if (_visualWaitEnemyTurn == null)
            {
                _visualWaitEnemyTurn = _chessUICreator.CreateVisualWaitEnemyTurn(_tVisualWaitEnemyTurnPlace, -1, false);
            }
        }

        private void HandleInputState(BaseCreatingPanel panel, bool isAdding)
        {
            if (isAdding)
            {
                _openedPanels.Add(panel);
                _inputManager.SetIgnoreClickableStuff(true);
            }
            else
            {
                _openedPanels.Remove(panel);

                panel.OnCreate -= HandleInputState;
                panel.OnClose -= HandleInputState;

                if (_openedPanels.Count == 0)
                    _inputManager.SetIgnoreClickableStuff(false);
            }
        }

        private void OnDestroy()
        {
            _matchEvents.OnDrawRequested -= ShowDrawAgreementPanel;
            if (_menuPanel != null)
                _menuPanel.OnClickSettingsButton -= ShowSettingsPanel;
            _classicChessScene.OnMatchFinished -= SetFriendlyMenuView;
            _classicChessScene.OnUserTurn -= HandleUserTurn;
            _classicChessScene.OnEnemyTurn -= HandleEnemyTurn;

            foreach (BaseCreatingPanel panel in _openedPanels) // по идее ведь они все должны удалиться на следующем кадре, так что нулов быть не должно.
            {
                panel.OnCreate -= HandleInputState;
                panel.OnClose -= HandleInputState;
            }
        }
    }
}