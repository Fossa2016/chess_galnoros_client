namespace FogSystem
{
    using System.Collections;
    using System.Collections.Generic;
    using UnityEngine;

    public class CameraDeapth : MonoBehaviour
    {
        void OnEnable()
        {
            GetComponent<Camera>().depthTextureMode = DepthTextureMode.Depth;
        }
    }
}