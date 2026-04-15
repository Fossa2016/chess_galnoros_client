namespace Fossium.UI
{
    using UnityEngine;
    using Zenject;

    public class FossiumUIInstaller : MonoInstaller
    {
        [SerializeField] private Hourglass _hourglassPrefab;

        public override void InstallBindings()
        {
            Container.Bind<Hourglass>()
                .FromInstance(_hourglassPrefab)
                .AsSingle();

            Container.BindFactory<Transform, Hourglass, Hourglass.FactoryHourglass>()
                .FromFactory<Hourglass.HourglassFactory>();

            Container.Bind<FossiumUICreator>().AsSingle();
        }
    }
}