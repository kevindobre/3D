using Core.State_Machine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Core.State_Machine 
{ 
public class StateMachine<T> where T : System.Enum
{

    public Dictionary<T, StateBase> dictionaryStates;
    private StateBase _currentState;
    public float timeToStartGame = 1.0f;

    public StateBase Currentstate
    {
        get { return _currentState; }
    }

    public void Init()
    {
            dictionaryStates = new Dictionary<T, StateBase>();
    }

    public void RegisterStates(T typeEnum,  StateBase state)
    {
        dictionaryStates.Add(typeEnum, state);
    }

    public void SwitchState(T state)
    {
        if (_currentState != null)
            _currentState.OnStateExit();

        _currentState = dictionaryStates[state];

        _currentState.OnStateEnter();
    }

    public void Update()
    {
        if (_currentState != null)
        {
            _currentState.OnStateStay();
        }
    }
}
}