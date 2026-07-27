using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;

[CreateAssetMenu(menuName = "Date/StateMachine/Player/CoyoteTime", fileName = "PlayerState_CoyoteTime")]
public class PlayerState_CoyoteTime : PlayerState
{
    //最大跑步速度
    [SerializeField] float runSpeed = 5f;

    [SerializeField] float coyoteTime = 0.1f;
    public override void Enter()
    {
        base.Enter();
        player.SetUseGravity(false);
        player.SetVelocityY(0f);
    }

    public override void Exit()
    {
        player.SetUseGravity(true);
    }

    public override void LogicUpdate()
    {
        if (input.Jump)
        {
            stateMachine.SwitchState(typeof(PlayerState_JumpUp));
        }

        if (StateDuration>coyoteTime|| !input.Move)
        {
            stateMachine.SwitchState(typeof(PlayerState_Fall));
        }

    }

    public override void PhysicsUpdate()
    {
        player.Move(runSpeed);
    }
}
