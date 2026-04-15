namespace Fossium.FossiumAuth
{

    using TMPro;
    using UnityEngine;
    using Zenject;

    public class PanelAccountCreate : PanelAuth
    {
        [SerializeField] private TMP_InputField _textInputID;
        [SerializeField] private TMP_InputField _textInputPassword;
        [SerializeField] private TMP_InputField _textInputName;

        [Inject] private ICreateAccount _accountCreator;

        public void OnCreateAccountClicked()
        {
            string id = StringUtils.CleanTrim(_textInputID.text);
            string password = StringUtils.CleanTrim(_textInputPassword.text);
            string name = StringUtils.CleanTrim(_textInputName.text);

            _ = _accountCreator.CreateAccount(id, password, name, bRememberMe);
        }
    }
}
