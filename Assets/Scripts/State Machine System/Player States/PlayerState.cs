using System.Collections;
using System.Collections.Generic;
using UnityEngine;


//玩家状态类,所有的状态的基类
public class PlayerState : ScriptableObject, IState
{
    [SerializeField] string stateName;

    [SerializeField,Range(0f,1f)] float transitionDuration = 0.1f;

    float stateStartTime;

    int stateMash;

    //当前状态的速度，供run和idle使用
    protected float currentSpeed;

    protected Animator animator;

    protected PlayerInput input;

    protected PlayerStateMachine stateMachine;

    protected PlayerController player;

    //判断动画是否播放完成
    protected bool IsAnimationFinished => StateDuration>=animator.GetCurrentAnimatorStateInfo(0).length;
    //状态持续时间
    protected float StateDuration => Time.time - stateStartTime;


    void OnEnable()
    {
        //动画字符串转Hash，优化性能
        stateMash = Animator.StringToHash(stateName);
    }

    //状态初始化，传入状态机需要的组件
    public void Initialize(Animator animator , PlayerController player,PlayerInput input,PlayerStateMachine stateMachine)
    {
        this.animator = animator;
        this.player = player;
        this.input = input;
        this.stateMachine = stateMachine;
    }

    public virtual void Enter()
    {

        //动画交叉淡化,在可编程对象输入动画名称切换
        animator.CrossFade(stateMash, transitionDuration);

        stateStartTime = Time.time;
    }

    public virtual void Exit()
    {
       
    }

    public virtual void LogicUpdate()
    {
       
    }

    public virtual void PhysicsUpdate()
    {
      
    }
}
