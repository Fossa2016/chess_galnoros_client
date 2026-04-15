namespace Chess.MainMenu {

    using Fossium.FossiumAuth;
    using UnityEngine;
    using Zenject;

    public class MainMenu : MonoBehaviour
    {
        private GameManager _gameManager;


        [Inject]
        private void Construct(GameManager game)
        {
            _gameManager = game;
        }

        private void Awake()
        {


        }
    }
}