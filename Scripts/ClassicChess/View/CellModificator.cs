namespace Chess 
{
    using UnityEngine;

    [CreateAssetMenu(menuName = "Chess/CellModificator")]
    public class CellModificator : ScriptableObject // одинаков для чёрной/белой клетки
    {
        public Material MaterialCell;
        public Material MaterialParticles;

        public Color LightColour;

        public float StartLifeTime;
        public float StartSpeed;
        public bool Use3D;
        public Vector3 Size3D;
        public float RateOverTime;
        public float NoiseStrength;        
        public float Duration;        
        public float StartSize; // if Use3D = false;      
    }
}