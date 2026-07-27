using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

//玩家控制器脚本
public class PlayerController : MonoBehaviour
{
    [SerializeField] VoidEventChannel Victory;
    PlayerGroundDetector groundDetector;
    PlayerInput input;
    new Rigidbody rigidbody;

    public AudioSource VoicePlayer { get; private set; }

    public bool isVictory { get; private set; }
    //空中跳跃标志
    public bool CanAirJump { get; set; }
    //判断跳跃逻辑
    public bool IsGrounded => groundDetector.IsGrounded;
    public bool IsFalling => rigidbody.velocity.y <= 0f && !IsGrounded;

    public float MoveSpeed => Mathf.Abs(rigidbody.velocity.x);

    void Awake()
    {
        groundDetector =GetComponentInChildren<PlayerGroundDetector>();
        input = GetComponent<PlayerInput>();
        rigidbody = GetComponent<Rigidbody>();
        VoicePlayer = GetComponentInChildren<AudioSource>();
    }
    //获取胜利状态
    private void OnEnable()
    {
        Victory.AddListener(OnLevelCleared);
    }
    private void OnDisable()
    {
        Victory.RemoveListener(OnLevelCleared);
    }
    void OnLevelCleared()
    {
        isVictory = true;
    }

    private void Start()
    {
        input.EnableGameplayInputs();
    }

    public void Move(float speed)
    {
        if(input.Move)
        {
            transform.localScale = new Vector3(input.AxisX, 1f, 1f);
        }

        SetVelocityX(speed * input.AxisX);
    }

    public void SetVelocity(Vector3 velocity)
    {
        rigidbody.velocity = velocity;
    }

    public void SetVelocityX(float velocityX)
    {
        rigidbody.velocity = new Vector3(velocityX, rigidbody.velocity.y, rigidbody.velocity.z);
    }

    public void SetVelocityY(float velocityY)
    {
        rigidbody.velocity = new Vector3(rigidbody.velocity.x, velocityY, rigidbody.velocity.z);
    }
    //公用的设置重力的方法
    public void SetUseGravity(bool value)
    {
        rigidbody.useGravity = value;
    }
    //玩家死亡脚本
    public void OnDefeated()
    {
        //关闭玩家输入
        input.DisableGameplayInputs();

        rigidbody.velocity = Vector3.zero;
        rigidbody.useGravity = false;
        rigidbody.detectCollisions = false;
        //切换到玩家失败状态
        GetComponent<StateMachine>().SwitchState(typeof(PlayerState_Defeated));
    }

}
