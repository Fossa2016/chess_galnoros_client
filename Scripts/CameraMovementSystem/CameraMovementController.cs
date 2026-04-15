namespace CameraMovementSystem
{
    using System;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using UnityEngine;
    using Core;

    public class CameraMovementController : ICleanUp
    {
        private CancellationTokenSource _movementCTS;
        private CleanupController _cleanupController;

        public CameraMovementController(CleanupController cleanupController)
        {
            _cleanupController = cleanupController;
            _cleanupController.Register(this);
        }

        public async Task ProcessMovementThroughPoints(Camera camera, List<TargetPointCameraMove> points)
        {
            if (camera == null || points == null || points.Count == 0)
            {
                Debug.Log("Invalid input data for camera movement");
                return;
            }

            _movementCTS?.Cancel();
            _movementCTS = new CancellationTokenSource();

            CancellationToken token = _movementCTS.Token;

            try
            {

                camera.transform.position = points[0].transform.position;
                camera.transform.rotation = points[0].transform.rotation;

                for (int i = 0; i < points.Count; i++)
                {
                    TargetPointCameraMove current = points[i];

                    // задержка на точке
                    if (current.timeDelayForStartMovingToNextPoint > 0)
                        await Task.Delay(TimeSpan.FromSeconds(current.timeDelayForStartMovingToNextPoint), token);

                    // если есть следующая точка — летим к ней
                    if (i < points.Count - 1)
                    {
                        TargetPointCameraMove next = points[i + 1];
                        await MoveCameraToPoint(camera, current, next, token);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                // движение отменено — это норм
            }
        }

        public void StopMovement()
        {
            _movementCTS?.Cancel();
        }

        private async Task MoveCameraToPoint(
            Camera camera,
            TargetPointCameraMove from,
            TargetPointCameraMove to,
            CancellationToken token)
        {
            // Vector3 startPos = from.transform.position;  // это вроде рывок вызывает при переходе меэжпереходе меж точками.
            Vector3 startPos = camera.transform.position;
            Vector3 targetPos = to.transform.position;

            Quaternion startRot = camera.transform.rotation;
            Quaternion targetRot = to.angleInWhatCameraShouldBeRotatedInThisPoint;

            Vector3 startEuler = CleanEuler(camera.transform.rotation);
            Vector3 targetEuler = to.targetEulerAngles;

            // Приводим startEuler к ближайшему представлению относительно target
            // чтобы Lerp шёл в нужную сторону
            startEuler = NormalizeEulerTo(startEuler, targetEuler);

            if (to.useMultiTurnRotation)
            {
                //targetEuler += from.extraRotationEuler;
                targetEuler = to.targetEulerAngles;
                Debug.Log(targetEuler);
            }

            float duration;
             
            bool linearSpeed = from.useSpeed;

            if (linearSpeed)
            {
                if (from.useArc && from.arcControlPoint != null)
                {
                    float length = EstimateBezierLength(startPos, from.arcControlPoint.position, targetPos);
                    duration = length / Mathf.Max(0.001f, from.speed);
                }
                else
                {
                    float distance = Vector3.Distance(startPos, targetPos);
                    duration = distance / Mathf.Max(0.001f, from.speed);
                }
            }
            else
            {
                duration = Mathf.Max(0.0001f, from.timeForNextPoint);
            }

            float rotateStartPercent = Mathf.Clamp01(from.fractionDistanceBeforeNextPointForRotate);

            float time = 0f;

            while (time < duration)
            {
                token.ThrowIfCancellationRequested();

                time += Time.deltaTime;
                float t = Mathf.Clamp01(time / duration);

                float smoothT;

                if (linearSpeed)
                {
                    smoothT = t; // всегда линейно
                }
                else
                {
                    if (from.steadySpeedPoint && to.steadySpeedPoint)
                        smoothT = t;
                    else if (from.steadySpeedPoint)
                        smoothT = EaseOut(t);
                    else if (to.steadySpeedPoint)
                        smoothT = EaseIn(t);
                    else
                        smoothT = EaseInOutFast(t);
                }

                if (from.useArc && from.arcControlPoint != null)
                {
                    Vector3 control = from.arcControlPoint.position;
                    camera.transform.position = EvaluateBezier(startPos, control, targetPos, smoothT);
                }
                else
                {
                    camera.transform.position = Vector3.Lerp(startPos, targetPos, smoothT);
                }

                // вращение
                if (rotateStartPercent < 1f)
                {
                    float rotateT = Mathf.InverseLerp(rotateStartPercent, 1f, t);
                    rotateT = Mathf.Clamp01(rotateT);

                    // сглаживание начала вращения
                    rotateT = EaseInOutFast(rotateT);

                    if (to.useMultiTurnRotation)
                    {
                        Vector3 currentEuler = new Vector3(
                            Mathf.Lerp(startEuler.x, targetEuler.x, rotateT),
                            Mathf.Lerp(startEuler.y, targetEuler.y, rotateT),
                            Mathf.Lerp(startEuler.z, targetEuler.z, rotateT)
                        );
                        camera.transform.rotation = Quaternion.Euler(currentEuler);
                    }
                    else
                    {
                        camera.transform.rotation = Quaternion.Slerp(startRot, targetRot, rotateT);
                    }
                }

                await Task.Yield();
            }
        }

        /// <summary>
        /// Быстрый разгон и торможение.
        /// Можно заменить на AnimationCurve.
        /// </summary>
        private float EaseInOutFast(float t)
        {
            // быстрый старт и конец
            return t * t * (3f - 2f * t);
        }

        private float EaseIn(float t)
        {
            return t * t;
        }

        private float EaseOut(float t)
        {
            return 1f - (1f - t) * (1f - t);
        }

        private Vector3 EvaluateBezier(Vector3 a, Vector3 b, Vector3 c, float t)
        {
            float u = 1f - t;
            return u * u * a + 2f * u * t * b + t * t * c;
        }

        private float EstimateBezierLength(Vector3 a, Vector3 b, Vector3 c, int steps = 20)
        {
            float length = 0f;
            Vector3 prev = a;

            for (int i = 1; i <= steps; i++)
            {
                float t = i / (float)steps;
                Vector3 p = EvaluateBezier(a, b, c, t);
                length += Vector3.Distance(prev, p);
                prev = p;
            }

            return length;
        }

        private Vector3 EvaluateBezierDerivative(Vector3 a, Vector3 b, Vector3 c, float t)
        {
            return 2f * (1f - t) * (b - a) + 2f * t * (c - b);
        }

        /// <summary>
        /// Приводит each компоненту start к ближайшему значению к target
        /// в пределах ±180°, НЕ меняя фактическую ориентацию.
        /// 
        /// Пример: start=350, target=10 → start станет -10 (то же что 350)
        /// Lerp(-10, 10) = 20° поворот вправо. Корректно.
        /// 
        /// Пример: start=10, target=1080 → start останется 10
        /// Lerp(10, 1080) = ~3 оборота. Корректно.
        /// </summary>
        private Vector3 NormalizeEulerTo(Vector3 start, Vector3 target)
        {
            return new Vector3(
                NormalizeAngleTo(start.x, target.x),
                NormalizeAngleTo(start.y, target.y),
                NormalizeAngleTo(start.z, target.z)
            );
        }

        private float NormalizeAngleTo(float start, float target)
        {
            start = start % 360f;
            if (start > 180f) start -= 360f;
            if (start < -180f) start += 360f;

            while (start > target + 360f) start -= 360f;
            while (start < target - 360f) start += 360f;

            if (start - target > 180f) start -= 360f;
            if (start - target < -180f) start += 360f;

            return start;
        }

        private Vector3 CleanEuler(Quaternion q)
        {
            if (q.w < 0f)
            {
                q.x = -q.x;
                q.y = -q.y;
                q.z = -q.z;
                q.w = -q.w;
            }
            return q.eulerAngles;
        }

        public void Dispose()
        {
            StopMovement();
        }
    }
}