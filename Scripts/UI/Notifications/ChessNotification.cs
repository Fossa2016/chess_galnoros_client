using LocalizationSystem;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore.Text;
using Zenject;

namespace NotificationSystem.Chess
{

    public class ChessNotification : AppearingNotification
    {
        // Своя фабрика
        public class FactoryChessNotif : PlaceholderFactory<Transform, ChessNotification> { }
        public class ChessNotifFactory : IFactory<Transform, ChessNotification>
        {
            private readonly DiContainer _container;
            private readonly GameObject _prefab;

            public ChessNotifFactory(DiContainer container, ChessNotification prefab)
            {
                _container = container;
                _prefab = prefab.gameObject;
            }

            public ChessNotification Create(Transform parent)
            {
                var instance = _container.InstantiatePrefabForComponent<ChessNotification>(
                    _prefab, parent
                );
                instance.SetParent(parent);
                return instance;
            }
        }

        public ChessNotification ShowChessNotification(ChessNotificationTheme theme, string keyLocalization, TYPE_NOTIFICATION typeNotification,
                                               float liveTime,
                                               bool shouldBeOnlyOneTextInGroup,
                                               bool shouldBeSpecifyControlPositionTextInGroup = false)
        {
            ApplyVisualization(theme);

            SetProperlyPositionAndType(keyLocalization, typeNotification, liveTime, shouldBeOnlyOneTextInGroup, shouldBeSpecifyControlPositionTextInGroup);

            return this;
        }

        private void ApplyVisualization(ChessNotificationTheme theme)
        {
            background.sprite = theme.spriteBackground;

            text.SetTextColourGradient(
                theme.topLeftColor,
                theme.topRightColor,
                theme.bottomLeftColor,
                theme.bottomRightColor
            );
        }
    }
}