namespace NotificationSystem
{
    using Core;
    using UnityEngine;
    using Zenject;
    using static AppearingNotification;

    public class NotificationController
    {
        [Inject] protected NotificationPlacementRegistry _notifPlacementRegistry;

        [Inject] private FactoryAppearNotif appNotifFactory;

        public AppearingNotification ShowNotification(string keyLocalization,
                                        TYPE_NOTIFICATION typeNotification,
                                        float liveTime,
                                        bool shouldBeOnlyOneTextInGroup,
                                        bool shouldBeSpecifyControlPositionTextInGroup = false)
        {
            Transform placement = _notifPlacementRegistry.GetPlacement();

            if (placement == null)
            {
                Logg.LogError("ќтсутствует место дл€ создани€ уведомлени€!");
                return null;
            }

            AppearingNotification notif = appNotifFactory.Create(placement);
            notif.SetProperlyPositionAndType(keyLocalization, typeNotification, liveTime, shouldBeOnlyOneTextInGroup, shouldBeSpecifyControlPositionTextInGroup);

            return notif;
        }
    }
}