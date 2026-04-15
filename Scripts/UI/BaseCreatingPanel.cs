namespace Chess.UI
{
    using System;
    using UnityEngine;

    public class BaseCreatingPanel : MonoBehaviour
    {
        public event Action<BaseCreatingPanel, bool> OnCreate;
        public event Action<BaseCreatingPanel, bool> OnClose;

        protected virtual void Awake()
        {
        }

        protected virtual void Start()
        {
            RaiseOnCreate();
        }

        protected void RaiseOnCreate()
        {
            OnCreate?.Invoke(this, true);
        }

        protected void RaiseOnClose()
        {
            OnClose?.Invoke(this, false);
        }

        protected virtual void OnDestroy()
        {
            RaiseOnClose();
        }
    }
}