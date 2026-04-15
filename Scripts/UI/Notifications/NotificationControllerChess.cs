namespace NotificationSystem
{
    using Core;
    using NotificationSystem.Chess;
    using UnityEngine;
    using Zenject;
    using static AppearingNotification;
    using static NotificationSystem.Chess.ChessNotification;

    public class NotificationControllerChess : NotificationController
    {
        [Inject] private FactoryChessNotif _chessNotifFactory;
        [Inject] private NotificationPlacementRegistryChess _notifChessPlacementRegistry;


        public AppearingNotification ShowChessNotification(ChessNotificationTheme theme, string keyLocalization,
                                        TYPE_NOTIFICATION typeNotification,
                                        float liveTime,
                                        bool shouldBeOnlyOneTextInGroup,
                                        bool shouldBeSpecifyControlPositionTextInGroup = false)
        {
            Transform placement = _notifChessPlacementRegistry.GetPlacementGameResultNotification();

            if (placement == null)
            {
                Logg.LogError("Отсутствует место для создания шахматного уведомления!");
                return null;
            }

            ChessNotification notif = _chessNotifFactory.Create(placement);
            notif.ShowChessNotification(theme, keyLocalization, typeNotification, liveTime, shouldBeOnlyOneTextInGroup, shouldBeSpecifyControlPositionTextInGroup);

            return notif;
        }
    }
}