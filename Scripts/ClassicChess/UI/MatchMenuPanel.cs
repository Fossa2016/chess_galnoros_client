namespace ClassicChess.UI
{
    using Chess.UI;
    using Core;
    using LocalizationSystem;
    using System;
    using UnityEngine;
    using UnityEngine.UI;
    using Zenject;

    public class MatchMenuPanel : BaseCreatingPanel
    {
        public class FactoryMatchMainMenu : PlaceholderFactory<Transform, bool, MatchMenuPanel> { }

        public class MatchMenuPanelFactory : IFactory<Transform, bool, MatchMenuPanel>
        {
            private readonly DiContainer _container;
            private readonly GameObject _prefab;

            public MatchMenuPanelFactory(DiContainer container, MatchMenuPanel prefab)
            {
                _container = container;
                _prefab = prefab.gameObject;
            }

            public MatchMenuPanel Create(Transform parent, bool matchFinished)
            {
                return _container.InstantiatePrefabForComponent<MatchMenuPanel>(_prefab, parent,
                    new object[] { matchFinished });
            }
        }

        public event Action OnClickSettingsButton;

        [SerializeField] private Button _buttonDraw;
        [SerializeField] private Button _buttonResign;
        [SerializeField] private Button _buttonRunAwayOrMenu;
        [SerializeField] private Button _buttonSettings;
        [SerializeField] private TextEdit _textButtonMeinMenu;

        [Inject] private EventBus.MatchEvents _matchEvents;
        [Inject] private ClassicChessScene _classicChessScene;

        private bool _friendlyMenu;

        [Inject]
        public void Construct(bool friendlyMenu)
        {
            _friendlyMenu = friendlyMenu;
        }

        protected override void Awake()
        {
            if (_friendlyMenu)
            {
                SetFriendlyMenuView();
            }

            _matchEvents.OnDrawResponsed += DrawResult; // когда ответ от оппонента прибыл
            _matchEvents.OnDrawAgreementResult += DrawResult; // наш ответ на запрос оппонента

        }

        public void SetFriendlyMenuView()
        {
            _buttonDraw.interactable = false;
            _buttonResign.interactable = false;

            _textButtonMeinMenu.Text = C.LocKeys.MeinMenu;

            _friendlyMenu = true;
        }

        public void SuggestDraw()
        {
            _matchEvents.OnMakeAskForDraw?.Invoke();
        }

        public void Resign()
        {
            Destroy(gameObject);
            _matchEvents.OnResignFromUser?.Invoke();
        }

        public void RunAwayOrGoMenu()
        {
            Destroy(gameObject);

            if (_friendlyMenu) // если матч окончен так или иначе уже или не начинался вовсе ещё
            {
                _ = _classicChessScene.TranslateIntoMainMenu();
            }
            else
            {
                _matchEvents.OnUserRunAway?.Invoke();
            }
        }

        public void Settings()
        {
            OnClickSettingsButton?.Invoke();
        }

        public void CloseGame()
        {
            Application.Quit();
        }

        private void DrawResult(bool isAgree)
        {
            if (isAgree)
            {
                SetFriendlyMenuView();
            }
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();

            _matchEvents.OnDrawResponsed -= DrawResult;
            _matchEvents.OnDrawAgreementResult -= DrawResult;
        }
    }
}