using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(menuName ="Date/StateMachine/Player/Fall", fileName="PlayerState_Fall")]

public class PlayerState_Fall : PlayerState
{
    [SerializeField] AnimationCurve speedCurve;
    [SerializeField] float MoveSpeed=5f;
    public override void LogicUpdate()
    {
        if (player.IsGrounded)
        {
            stateMachine.SwitchState(typeof(PlayerState_Land));
        }

        if(input.Jump)
        {
            if(player.CanAirJump)
            stateMachine.SwitchState(typeof(PlayerState_AirJump));

            input.SetJumpInputBufferTimer();
        }
    }

    public override void PhysicsUpdate()
    {
        player.SetVelocityY(speedCurve.Evaluate(StateDuration));

        player.Move(MoveSpeed);

    }


}
