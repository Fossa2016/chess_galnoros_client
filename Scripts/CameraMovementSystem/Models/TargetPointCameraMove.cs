namespace CameraMovementSystem
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using UnityEngine;

    public class TargetPointCameraMove : MonoBehaviour
    {
        public float timeForNextPoint = 1f; // время, за которое камера должна долетать до следующей точки
        public float fractionDistanceBeforeNextPointForRotate = 0.9f; // 1 - для игнорирования этого параметра. Доля пути, которая должна быть пройдена, чтоб камера начала разворачиваться
                                                                      // в целевое направление следующей точки.
        public float timeDelayForStartMovingToNextPoint = 0f; // время, которое мы ждём на этой точке перед началом движения к следующей.
        public bool steadySpeedPoint = false; // если true, то не происходит замедления при подходе к данной точке, а также ускорения при старте от неё. Скорость вокруг неё постоянная
                                              // и максимальная.
        public bool useSpeed = false; // если true, будет игнорироваться время и будем двигаться с постоянной скоростью
        public float speed = 5; // скорость, с которой движемся, если useSpeed = true;
        public Transform arcControlPoint; // точка, через которую проходит дуга, если useArc = true;
        public bool useArc = false; // считать движенеи по дуге через точку.
        public bool useMultiTurnRotation = false; // поворачиваем камеру к заданному направлению следующей точки по кратчайшему расстоянию или по градусам эйлера (через Quaternion)


        [Header("Rotation")]
        public Vector3 targetEulerAngles; // сюда руками или через кнопку

        [NonSerialized] public Quaternion angleInWhatCameraShouldBeRotatedInThisPoint; // то направление, в которое камера должна смотреть в заданной точке.

        [SerializeField] private Transform _tNextPointForDrawArc;

        private void Awake()
        {
            angleInWhatCameraShouldBeRotatedInThisPoint = transform.rotation;
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            angleInWhatCameraShouldBeRotatedInThisPoint = transform.rotation;
        }

        private void OnDrawGizmos()
        {
            if (EditorDebugger.Instance == null || !EditorDebugger.Instance.drawCameraBounds) return;

            if (useArc && arcControlPoint != null)
            {
                Gizmos.color = Color.cyan;

                Vector3 prev = transform.position;

                for (int i = 1; i <= 20; i++)
                {
                    float t = i / 20f;
                    Vector3 p = EvaluateBezier(transform.position, arcControlPoint.position, GetPositionNextPoint(), t);
                    Gizmos.DrawLine(prev, p);
                    prev = p;
                }
            }
            else
            {
                // Рисуем прямую линию
                Gizmos.color = Color.cyan;
                Gizmos.DrawLine(transform.position, GetPositionNextPoint());
            }
        }

        private Vector3 EvaluateBezier(Vector3 a, Vector3 b, Vector3 c, float t)
        {
            float u = 1f - t;
            return u * u * a + 2f * u * t * b + t * t * c;
        }

        private Vector3 GetPositionNextPoint()
        {
            int indexInParent = transform.GetSiblingIndex();

            if (indexInParent >= transform.parent.childCount - 1) return transform.position;

            Transform tNextPoint = transform.parent.GetChild(indexInParent + 1);

            return tNextPoint.position;
        }

        [ContextMenu("Capture Current Rotation")]
        private void CaptureRotation()
        {
            // берёт текущие euler из инспектора (до нормализации в рантайме)
            targetEulerAngles = transform.localEulerAngles;
            UnityEditor.EditorUtility.SetDirty(this);
        }
#endif
    }

}
