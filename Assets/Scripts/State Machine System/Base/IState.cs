using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//状态接口
public interface IState
{
    void Enter();

    void Exit();

    //状态更新
    void LogicUpdate();

    void PhysicsUpdate();
}
