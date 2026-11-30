using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Core.Singleton;
using Core.State_Machine;

public class GameManager : Singleton<GameManager>
{
    public enum GameState
    {
        INTRO,
        GAMEPLAY,
        PAUSE,
        Win,
        LOSE
    }
    public StateMachine<GameState> stateMachine;
    private void Awake()
    {
        Init();
    }
    public void Init()
    {
        stateMachine = new StateMachine<GameState>();

        stateMachine.Init();
        stateMachine.RegisterStates(GameState.INTRO, new GMStateIntro());
        stateMachine.RegisterStates(GameState.GAMEPLAY, new StateBase());
        stateMachine.RegisterStates(GameState.PAUSE, new StateBase());
        stateMachine.RegisterStates(GameState.Win, new StateBase());
        stateMachine.RegisterStates(GameState.LOSE, new StateBase());

        stateMachine.SwitchState(GameState.INTRO);
    }
}
