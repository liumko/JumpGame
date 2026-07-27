using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Date/StateMachine/Player/Float", fileName = "PlayerState_Float")]
public class PlayerState_Float : PlayerState
{
    [SerializeField] VoidEventChannel palyerDefeatedEventChannel;

    [SerializeField] float floatingSpeed=0.2f;
    //偏移值
    [SerializeField] Vector3 floatingPositionOffset;
    //偏移到的位置
    Vector3 floatingPosition;
    [SerializeField] ParticleSystem vfx;
    [SerializeField]Vector3 vfxOffset;
    public override void Enter()
    {
        base.Enter();
        palyerDefeatedEventChannel.Broadcast();
        //生成特效
        Transform playerTransform=player.transform;
        Vector3 vfxPosition =playerTransform.position+new Vector3(playerTransform.localScale.x*vfxOffset.x,vfxOffset.y);
        Instantiate(vfx,vfxPosition,Quaternion.identity,playerTransform);
        //开始偏移到首位
        floatingPosition=player.transform.position+floatingPositionOffset;
    }

    public override void LogicUpdate()
    {
        Transform playerTransform = player.transform;
        if(Vector3.Distance(playerTransform.position,floatingPosition)>floatingSpeed*Time.deltaTime)
        {
            playerTransform.position=Vector3.MoveTowards(playerTransform.position,floatingPosition,floatingSpeed*Time.deltaTime);
        }
        else
        {
            floatingPosition+=(Vector3)Random.insideUnitCircle;
        }
    }
}
