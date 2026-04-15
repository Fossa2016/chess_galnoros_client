namespace FsmSystem
{
    using System;
    using System.Collections.Generic;

    public class Fsm
    {
        public FsmState StateCurrent { get; private set; } // ‡ ÏÓÊÌÓ ·˚ÎÓ ·˚ ÌÂ ËÁÏÂÌËÚ¸ Ì‡ public, ‡ ‰Ó·‡‚ËÚ¸ ˝ÚÓ:
                                                           // public FsmState stateCurrent { get => StateCurrent; set => StateCurrent = value; }

        private Dictionary<Type, FsmState> _states = new Dictionary<Type, FsmState>();

        public void AddState(FsmState state)
        {
            _states.Add(state.GetType(), state);
        }

        public void SetState<T>(Dictionary<string, object> initialConditionsEntering = null) where T : FsmState
        {
            var type = typeof(T);
            if (StateCurrent?.GetType() == type)
            {
                return;
            }

            if (_states.TryGetValue(type, out var newState))
            {
                StateCurrent?.Exit();
                StateCurrent = newState;
                StateCurrent.Enter(initialConditionsEntering);

            }
            else
            {
                //Debug.Log("«¿¡€À» ƒŒ¡¿¬»“‹ —Œ—“ŒﬂÕ»≈!?!?  ¿ Œ…  ŒÿÃ¿–!!!");
            }
        }


        public void Update()
        {
            StateCurrent?.Update();
        }
        public void FixedUpdate()
        {
            StateCurrent?.FixedUpdate();
        }

        public void OnEnable()
        {
            StateCurrent?.OnEnable();
        }
        public void OnDisable()
        {
            StateCurrent?.OnDisable();
        }

    }
}