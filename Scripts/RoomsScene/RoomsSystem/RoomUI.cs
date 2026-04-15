namespace Rooms
{
    using ClassicChess.ChessLogic;
    using Core;
    using Core.InputSystem;
    using LocalizationSystem;
    using LogicViewBinder;
    using TMPro;
    using UnityEngine;
    using UnityEngine.EventSystems;
    using UnityEngine.UI;
    using Zenject;

    public class RoomUI : MonoBehaviour, IView<Room>, IPointerClickHandler
    {
        [SerializeField] private TextEdit _textRoomOwnerName;
        [SerializeField] private Image _yourColourImage;
        [SerializeField] private Sprite _whiteColourSprite;
        [SerializeField] private Sprite _blackColourSprite;
        [SerializeField] private GameObject _closeButton;

        [Inject] private IRoomSounder _roomSounder;

        private PieceColor _colour;
        private string _userName;

        public Room Logic { get; set; }

        public void SetName(string name)
        {
            _userName = name;
            _textRoomOwnerName.notLocalizableText = name;
            _textRoomOwnerName.UpdateText();
        }

        public void SetColour(PieceColor colour)
        {
            _colour = colour;

            Sprite sprite = colour == PieceColor.White? _whiteColourSprite : _blackColourSprite;
            _yourColourImage.sprite = sprite;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            Logg.Log("?");
            Logic.JoinRoom();
        }
        public void RoomWasClicked()
        {
            Logg.Log(",,,");
            _roomSounder.PlaySoundJoinRoom();
            Logic.JoinRoom();
        }

        public void OnCloseClick()
        {
            Logic.CloseRoom();
        }

        public void OnRoomClick()
        {
            Logic.CloseRoom();
        }

        public void SetButtonCloseVisibility(bool visibilityCloseButton)
        {
            _closeButton.SetActive(visibilityCloseButton);
        }
    }
}