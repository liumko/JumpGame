using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//玩家状态机，持有所有玩家状态类，进行管理与初始化
public class PlayerStateMachine : StateMachine
{

    //玩家状态类，使用[CreateAssetMenu]创建成ScriptableObject资源，方便在编辑器中进行管理和切换
    [SerializeField] PlayerState[] states;

    Animator animator;

    PlayerController player;

    PlayerInput input;


    void Awake()
    {
        animator = GetComponentInChildren<Animator>();

        input = GetComponent<PlayerInput>();

        player = GetComponent<PlayerController>();

        stateTable = new Dictionary<System.Type, IState>(states.Length);


        //初始化状态类，传入动画组件和状态机本身
        foreach (PlayerState state in states)
        {
            //初始化
            state.Initialize(animator,player, input,this);
            stateTable.Add(state.GetType(), state);
        }
    }

    private void Start()
    {
        SwitchOn(stateTable[typeof(PlayerState_Idle)]);
    }

}
