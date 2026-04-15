namespace FsmSystem
{
    using System.Collections.Generic;
    using UnityEngine;

    public abstract class FsmState
    {
        protected readonly Fsm fsm;


        public FsmState(Fsm fsm)
        {
            this.fsm = fsm;
        }

        public virtual void Enter(Dictionary<string, object> initialConditionsEntering) { }
        public virtual void EnterNew(params object[] parameters) { }
        public virtual void Exit() { }
        public virtual void Update() { }
        public virtual void FixedUpdate() { }
        public virtual void OnEnable() { }
        public virtual void OnDisable() { }
        public virtual void OnDestroy() { }
        public virtual void Dispose() { }


    }
}