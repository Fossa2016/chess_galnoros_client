namespace CameraMovementSystem
{
    using CameraMovementSystem;
    using System.Collections;
    using System.Collections.Generic;
    using UnityEngine;

    public class CameraNavigationIntro : MonoBehaviour
    {
        public List<TargetPointCameraMove> mainWay = new();
        public List<TargetPointCameraMove> secondWay = new();
        public List<TargetPointCameraMove> hidingEnvironmentWay = new();
        public List<TargetPointCameraMove> risingEnvironmentWay = new();
        public List<TargetPointCameraMove> hidingEnvironmentWayEnd = new();

        [SerializeField] private Transform _mainWayPathContainer;
        [SerializeField] private Transform _secondWayPathContainer;
        [SerializeField] private Transform _hidingEnvironmentWayContainer;
        [SerializeField] private Transform _risingEnvironmentWayContainer;
        [SerializeField] private Transform _risingEnvironmentWayEndContainer;


        private void Awake()
        {
            foreach (Transform t in _mainWayPathContainer)
            {
                mainWay.Add(t.GetComponent<TargetPointCameraMove>());
            }
            foreach (Transform t in _secondWayPathContainer)
            {
                secondWay.Add(t.GetComponent<TargetPointCameraMove>());
            }
            foreach (Transform t in _hidingEnvironmentWayContainer)
            {
                hidingEnvironmentWay.Add(t.GetComponent<TargetPointCameraMove>());
            }
            foreach (Transform t in _risingEnvironmentWayContainer)
            {
                risingEnvironmentWay.Add(t.GetComponent<TargetPointCameraMove>());
            }
            foreach (Transform t in _risingEnvironmentWayEndContainer)
            {
                hidingEnvironmentWayEnd.Add(t.GetComponent<TargetPointCameraMove>());
            }
        }
    }
}