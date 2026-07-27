using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Date/StateMachine/Player/AirJump", fileName = "PlayerState_AirJump")]
public class PlayerState_AirJump :PlayerState
{
    [SerializeField] float jumpForce = 8f;
    [SerializeField] float MoveSpeed = 5f;
    [SerializeField] ParticleSystem jumpVFX;
    [SerializeField] AudioClip jumpSFX;
    public override void Enter()
    {
        base.Enter();
        player.VoicePlayer.PlayOneShot(jumpSFX);
        player.CanAirJump = false;
        player.SetVelocityY(jumpForce);
        //传入需要的特效
        Instantiate(jumpVFX, player.transform.position, Quaternion.identity);
    }

    public override void LogicUpdate()
    {
        if (input.StopJump || player.IsFalling)
        {
            stateMachine.SwitchState(typeof(PlayerState_Fall));
        }
    }
    public override void PhysicsUpdate()
    {
        player.Move(MoveSpeed);
    }


}
