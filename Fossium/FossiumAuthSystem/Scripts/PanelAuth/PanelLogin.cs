namespace Fossium.FossiumAuth
{
    using TMPro;
    using UnityEngine;
    using UnityEngine.UI;
    using Zenject;

    public class PanelLogin : PanelAuth
    {
        [SerializeField] private TMP_InputField _textInputID;
        [SerializeField] private TMP_InputField _textInputPassword;

        [Inject] private ILogin _accountLoginer;

        public void OnLoginClicked()
        {
            string id = StringUtils.CleanTrim(_textInputID.text);
            string password = StringUtils.CleanTrim(_textInputPassword.text);

            _ = _accountLoginer.Login(id, password, bRememberMe);
        }
    }
}
