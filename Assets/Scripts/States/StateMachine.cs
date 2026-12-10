using System;
using System.Collections.Generic;
using States.Interfaces;

namespace States
{
    public class StateMachine
    {
       private readonly Dictionary<Type, IGameState> m_states = new();
       private IGameState m_currentState;

       public void Register(IGameState state)
       {
        m_states.Add(state.GetType(), state);
       }
       
       public void ChangeState<TState>() where TState : IGameState
       {
        m_currentState?.Exit();
        m_currentState = m_states[typeof(TState)];
        m_currentState.Enter();
       }

       public void Update()
       {
            if (m_currentState is IUpdatable updatable)
            {
                updatable.Update();
            }
       }
    }
}
