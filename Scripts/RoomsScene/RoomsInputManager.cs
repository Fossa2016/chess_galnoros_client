namespace Rooms
{
    using System;
    using System.Collections;
    using UnityEngine;
    using Core.InputSystem;

    public class RoomsInputManager : MonoBehaviour
    {
        [SerializeField] private Camera _camera;

        public Action OnMouseLeftClick { get; set; }
        public Action OnMouseRightClick { get; set; }
        public Camera Camera { get { return _camera; } }

        private void Update()
        {
            if (Input.GetMouseButtonDown(1)) // œ Ã
            {
                OnMouseRightClick?.Invoke();

                return;
            }
            if (Input.GetMouseButtonDown(0)) // À Ã
            {
                Ray ray = _camera.ScreenPointToRay(Input.mousePosition);

                if (Physics.Raycast(ray, out RaycastHit hit))
                {
                    IClickable clickable = hit.collider.GetComponentInParent<IClickable>();

                    if (clickable != null)
                    {
                        clickable.OnClick();

                        return;
                    }
                }

                OnMouseLeftClick?.Invoke();
            }
        }
    }
}