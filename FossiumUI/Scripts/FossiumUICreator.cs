namespace Fossium.UI
{
    using Core;
    using UnityEngine;
    using Zenject;
    using static Fossium.UI.Hourglass;

    public class FossiumUICreator
    {
        private readonly FactoryHourglass _hourglassFactory;

        public FossiumUICreator(FactoryHourglass hourglassFactory)
        {
            _hourglassFactory = hourglassFactory;
        }

        public Hourglass CreateHourglass(Transform parent, int waitTime, bool showCountdown = true)
        {
            Logg.Log("Какого хуя?");
            var hourglass = _hourglassFactory.Create(parent);
            hourglass.Initialize(waitTime, showCountdown);
            return hourglass;
        }
    }
}