namespace Chess 
{
    using UnityEngine;

    [CreateAssetMenu(menuName = "Chess/CellTheme")]
    public class CellTheme : ScriptableObject
    {
        public Material Default;
        public Material ValidMove;
        public Material ValidAttack;

        public Material MaterialMoveParticiple;
        public Material MaterialAttackParticiple;

        public Color AttackColourCellLight;
        public Color MoveColourCellLight;
        // потом сюда добавишь Check, LastMove, Selected и т.д.
    }
}