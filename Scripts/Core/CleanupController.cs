namespace Core
{

    using System.Collections.Generic;
    using System;

    public class CleanupController
    {
        private readonly List<IDisposable> _disposablesAll = new();
        private readonly List<IDisposable> _disposablesScene = new();

        public void Register(IDisposable disposable)
        {
            _disposablesAll.Add(disposable);
        }
        public void RegisterDisposeSceneChanged(IDisposable disposable)
        {
            _disposablesScene.Add(disposable);
        }

        public void DisposeAll()
        {
            foreach (var d in _disposablesAll)
            {
                d.Dispose();
            }
            foreach (var d in _disposablesScene)
            {
                d.Dispose();
            }

            _disposablesAll.Clear();
            _disposablesScene.Clear();
        }

        public void DisposeSceneDisposes()
        {
            foreach (var d in _disposablesScene)
                d.Dispose();

            _disposablesScene.Clear();
        }
    }
}