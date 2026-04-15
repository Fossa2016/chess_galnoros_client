namespace Core.InputSystem
{
    using Chess;
    using System;
    using System.Collections;
    using UnityEngine;

    public class InputManager : MonoBehaviour
    {
        [SerializeField] private Camera _camera;

        private bool _ignoreClickableStuff;
        private bool _ignoreListeningSpecifiedInput = false;

        public Action OnMouseLeftClick { get; set; }
        public Action OnMouseRightClick { get; set; }
        public Action<Cell3D> OnCellClick { get; set; }
        public Action<Figure3D> OnFigureClick { get; set; }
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
                //if (_ignoreListeningSpecifiedInput) return;

                Ray ray = _camera.ScreenPointToRay(Input.mousePosition);

                if (Physics.Raycast(ray, out RaycastHit hit))
                {
                    //Debug.Log($" ÎËÍÌÛÎË ÔÓ {hit.collider.gameObject.name}");

                    IClickable clickable = hit.collider.GetComponentInParent<IClickable>();

                    if (clickable != null && !_ignoreClickableStuff)
                    {
                        Cell3D cell3D = hit.collider.GetComponent<Cell3D>();

                        if (cell3D != null)
                        {
                            OnCellClick?.Invoke(cell3D);
                        }

                        Figure3D figure3D = hit.collider.GetComponentInParent<Figure3D>();

                        if (figure3D != null)
                        {
                            OnFigureClick?.Invoke(figure3D);
                        }

                        clickable.OnClick();                    

                        return;
                    }
                }

                OnMouseLeftClick?.Invoke();
            }
        }

        public void SetIgnoreClickableStuff(bool value)
        {
            _ignoreClickableStuff = value;
        }

        public void SetIgnoringListeningSpecifiedInput(bool value)
        {
            StartCoroutine(DelayChanginListeningInput(value));
        }

        IEnumerator DelayChanginListeningInput(bool value)
        {
            yield return null;

            _ignoreListeningSpecifiedInput = value;
        }
    }
}