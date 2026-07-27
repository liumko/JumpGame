using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

//玩家输入脚本
public class PlayerInput : MonoBehaviour
{
    [SerializeField] float jumpInputBufferTime = 0.2f;

    //协程缓冲
    WaitForSeconds WaitJumpInputBufferTime;

    PlayerInputAction action;

    public bool HasJumpInputBuffer { get; set; }

    Vector2 axes => action.Gameplay.Axes.ReadValue<Vector2>();
    public bool Jump => action.Gameplay.Jump.WasPressedThisFrame();

    public bool StopJump => action.Gameplay.Jump.WasReleasedThisFrame();

    //判断是否在移动
    public bool Move =>AxisX != 0f;

    public float AxisX => axes.x;

    private void Awake()
    {
        action = new PlayerInputAction();
        WaitJumpInputBufferTime = new WaitForSeconds(jumpInputBufferTime);
    }

    private void OnEnable()
    {
        //匿名函数
       action.Gameplay.Jump.canceled+=delegate
       { 
           HasJumpInputBuffer = false;
       };
    }

    /*private void OnGUI()
    {
        Rect rect = new Rect(200, 200, 200, 200);
        string message = "Has Jump Input Buffer:" + HasJumpInputBuffer;

        GUIStyle style = new GUIStyle();
        style.fontSize = 20;
        style.fontStyle = FontStyle.Bold;

        GUI.Label(rect, message,style);
    }*/

    public void EnableGameplayInputs()
    {
        action.Gameplay.Enable();
        Cursor.lockState=CursorLockMode.Locked;
    }

    //玩家死亡时禁用输入
    public void DisableGameplayInputs()
    {
        action.Gameplay.Disable();
        Cursor.lockState=CursorLockMode.None;
    }

    public void SetJumpInputBufferTimer()
    {
        StopCoroutine(nameof(JumpInputBufferCoroutine));
        StartCoroutine(nameof(JumpInputBufferCoroutine));

    }
    IEnumerator JumpInputBufferCoroutine()
    {
        HasJumpInputBuffer = true;
        yield return WaitJumpInputBufferTime;
        HasJumpInputBuffer = false;
    }
}
