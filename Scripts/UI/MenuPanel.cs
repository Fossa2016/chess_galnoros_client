namespace Chess.UI
{

    using UnityEngine;
    using System;
    using Zenject;

    public class MenuPanel : MonoBehaviour
    {
        public class FactoryMainMenu : PlaceholderFactory<Transform, MenuPanel> { }

        public class MenuPanelFactory : IFactory<Transform, MenuPanel>
        {
            private readonly DiContainer _container;
            private readonly GameObject _prefab;

            public MenuPanelFactory(DiContainer container, MenuPanel prefab)
            {
                _container = container;
                _prefab = prefab.gameObject;
            }

            public MenuPanel Create(Transform parent)
            {
                return _container.InstantiatePrefabForComponent<MenuPanel>(_prefab, parent);
            }
        }

        [Inject] private SceneController _sceneController;

        public Action OnSettingsRequested { get; set; }

        public void OnMeinMenuClick()
        {
            _sceneController.ChangeScene(C.Scenes.MainMenu);
        }

        public void OnSettingsClick()
        {
            OnSettingsRequested?.Invoke();
        }

        public void CloseGame()
        {
            Application.Quit();
        }
    }
}