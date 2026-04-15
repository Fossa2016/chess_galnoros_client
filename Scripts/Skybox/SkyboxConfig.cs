
namespace SkyboxSystem
{
    using System;
    using UnityEngine;

    [Serializable]
    public class SkyboxConfig
    {
        public Material Space;
        public Material SunSet;
        public Material CloudSky;

        public Material Get(SkyboxController.Skyboxed type)
        {
            return type switch
            {
                SkyboxController.Skyboxed.Space => Space,
                SkyboxController.Skyboxed.SunSet => SunSet,
                SkyboxController.Skyboxed.CloudSky => CloudSky,
                _ => null
            };
        }
    }
}
