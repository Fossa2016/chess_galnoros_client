using AudioSystem;
using UnityEngine;
using Zenject;

public class ButtonClickSound : MonoBehaviour
{
    [Inject] private IButtonClickSounder _gameAudio;

    public void MakeClickSound()
    {
        _gameAudio.PlayButtonClick();
    }
}