using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Light Settings/LightSettings")]
public class EnvironmentState : ScriptableObject
{
    public float darkAmbientIntensity;
    public float emittersIntensity = -1f; // -1f знаменует, что интенсиность должна быть равна той, которая была у эмитера при старте сцены, то есть его _maxBrightness
    public float darkSkyboxExposure;
    public Color colorPlanetMaterial; // по идее можно заменить на планеты в целом.
    public Color colorAmbientLight;
}
