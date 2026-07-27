using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//状态机，持有所有状态类，进行管理与切换和功能实现
public class StateMachine : MonoBehaviour
{
    IState currentState;

    protected Dictionary<System.Type, IState> stateTable;

    private void Update()
    {
        currentState.LogicUpdate();
    }

    private void FixedUpdate()
    {
        currentState.PhysicsUpdate();
    }

    //所有状态类的入口，传入初始状态
    protected void SwitchOn(IState newState)
    {
        currentState = newState;
        currentState.Enter();
    }

    public void SwitchState(IState newState)
    {
        currentState.Exit();
        currentState = newState;
        currentState.Enter();
    }

    public void SwitchState(System.Type newStateType)
    {
       SwitchState(stateTable[newStateType]);
    }
}
