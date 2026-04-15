namespace CameraMovementSystem
{
    using System.Collections;
    using System.Collections.Generic;
    using UnityEngine;

    public class CameraNavigationMainMenu : MonoBehaviour
    {
        public List<TargetPointCameraMove> classicChessPointsCameraMove = new();
        public List<TargetPointCameraMove> galnorosChessPointsCameraMove = new();

        [SerializeField] private Transform _tClassicChessPathContainer;
        [SerializeField] private Transform _tGalnorosChessPathContainer;


        private void Awake()
        {
            foreach (Transform t in _tClassicChessPathContainer)
            {
                classicChessPointsCameraMove.Add(t.GetComponent<TargetPointCameraMove>());
            }
            foreach (Transform t in _tGalnorosChessPathContainer)
            {
                galnorosChessPointsCameraMove.Add(t.GetComponent<TargetPointCameraMove>());
            }
        }
    }
}