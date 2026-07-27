using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CreateAssetMenu(menuName = "Date/StateMachine/Player/JumpUp", fileName = "PlayerState_JumpUp")]

public class PlayerState_JumpUp : PlayerState
{
    [SerializeField] float jumpForce = 8f;
    [SerializeField] float MoveSpeed = 5f;
    [SerializeField] ParticleSystem jumpVFX;
    [SerializeField] AudioClip jumpSFX;
    public override void Enter()
    {
        base.Enter();
        player.VoicePlayer.PlayOneShot(jumpSFX);
        input.HasJumpInputBuffer = false;
        player.SetVelocityY(jumpForce);
        Instantiate(jumpVFX,player.transform.position,Quaternion.identity);
    }
    public override void LogicUpdate()
    {
        if (input.StopJump||player.IsFalling)
        {
            stateMachine.SwitchState(typeof(PlayerState_Fall));
        }
    }
    public override void PhysicsUpdate()
    {
        player.Move(MoveSpeed);
    }

    
}
