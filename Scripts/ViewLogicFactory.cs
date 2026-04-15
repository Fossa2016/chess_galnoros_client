namespace LogicViewBinder
{
    using UnityEngine;
    using Zenject;

    public interface IView<TLogic>
    {
        TLogic Logic { get; set; }
    }

    public interface ILogic<TView>
    {
        TView View { get; set; }
    }

    public class ViewLogicFactory<TView, TLogic>
        where TView : MonoBehaviour, IView<TLogic>
        where TLogic : class, ILogic<TView>
    {
        private readonly DiContainer _container;
        private readonly GameObject _prefab;
        private readonly Transform _parent;

        public ViewLogicFactory(DiContainer container, GameObject prefab, Transform parent)
        {
            _container = container;
            _prefab = prefab;
            _parent = parent;
        }

        public (TView view, TLogic logic) Create()
        {
            var view = _container.InstantiatePrefabForComponent<TView>(_prefab, _parent);
            var logic = _container.Instantiate<TLogic>();
            view.Logic = logic;
            logic.View = view;
            return (view, logic);
        }
    }
}