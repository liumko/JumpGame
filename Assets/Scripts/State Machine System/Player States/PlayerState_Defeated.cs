using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Date/StateMachine/Player/Defeated", fileName = "PlayerState_Defeated")]
public class PlayerState_Defeated : PlayerState
{
    [SerializeField] ParticleSystem vfx;
    [SerializeField] AudioClip[] voice;
    //死亡时播放audioclip与vfx
    public override void Enter()
    {
        base.Enter();

        Instantiate(vfx, player.transform.position, Quaternion.identity);
        AudioClip deathVoice =voice[Random.Range(0, voice.Length)];
        player.VoicePlayer.PlayOneShot(deathVoice);
    }

    public override void LogicUpdate()
    {
        if(IsAnimationFinished)
        {
            stateMachine.SwitchState(typeof(PlayerState_Float));
        }
    }

}
