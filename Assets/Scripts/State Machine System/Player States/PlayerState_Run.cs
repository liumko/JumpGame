using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Date/StateMachine/Player/Run", fileName = "PlayerState_Run")]
public class PlayerState_Run : PlayerState
{
    //最大跑步速度
    [SerializeField]float runSpeed = 5f;
    //当前加速度
    [SerializeField]float acceleration = 5f;
    public override void Enter()
    {
       base.Enter();
        currentSpeed = player.MoveSpeed;
    }

    public override void LogicUpdate()
    {
        if (input.Jump)
        {
            stateMachine.SwitchState(typeof(PlayerState_JumpUp));
        }

        if (!input.Move)
        {
            stateMachine.SwitchState(typeof(PlayerState_Idle));
        }

        if(!player.IsGrounded)
        {
            stateMachine.SwitchState(typeof(PlayerState_CoyoteTime));
        }

        //慢慢加速到跑步速度
        currentSpeed = Mathf.MoveTowards(currentSpeed, runSpeed, acceleration * Time.deltaTime);
    }

    public override void PhysicsUpdate()
    {
        player.Move(currentSpeed);
    }
}
