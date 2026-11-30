using Core.State_Machine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static GameManager;

public class FSMExample : MonoBehaviour
{
   public enum ExampleEnum
    {
        State_ONE,
        State_TWO,
        State_THREE,
    }
    public StateMachine<ExampleEnum> stateMachine;

    private void Start()
    {
        stateMachine = new StateMachine<ExampleEnum>();
        stateMachine.Init();
        stateMachine.RegisterStates(ExampleEnum.State_ONE, new StateBase());
        stateMachine.RegisterStates(ExampleEnum.State_TWO, new StateBase());
        stateMachine.RegisterStates(ExampleEnum.State_THREE, new StateBase());

        stateMachine.SwitchState(ExampleEnum.State_ONE);
    }
}