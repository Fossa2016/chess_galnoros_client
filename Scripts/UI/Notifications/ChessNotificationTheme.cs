namespace NotificationSystem.Chess
{
    using System.Collections;
    using System.Collections.Generic;
    using UnityEngine;

    [CreateAssetMenu(menuName = "Chess/NotificationTheme")]
    public class ChessNotificationTheme : ScriptableObject
    {
        [Header("Text color gradient")]

        public Color topLeftColor;
        public Color topRightColor;
        public Color bottomLeftColor;
        public Color bottomRightColor;

        public Sprite spriteBackground;
    }
}