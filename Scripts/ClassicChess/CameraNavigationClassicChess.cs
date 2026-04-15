namespace CameraMovementSystem
{
    using CameraMovementSystem;
    using System.Collections;
    using System.Collections.Generic;
    using UnityEngine;

    public class CameraNavigationClassicChess : MonoBehaviour
    {
        public List<TargetPointCameraMove> whiteSideWay = new();
        public List<TargetPointCameraMove> blackSideWay = new();

        [SerializeField] private Transform _whiteSideWayContainer;
        [SerializeField] private Transform _blackSideWayContainer;


        private void Awake()
        {
            foreach (Transform t in _whiteSideWayContainer)
            {
                whiteSideWay.Add(t.GetComponent<TargetPointCameraMove>());
            }
            foreach (Transform t in _blackSideWayContainer)
            {
                blackSideWay.Add(t.GetComponent<TargetPointCameraMove>());
            }
        }
    }
}