using UnityEngine;

//关于门的控制
public class Gate : MonoBehaviour
{
    [SerializeField] VoidEventChannel EventChannel;

    private void OnEnable()
    {
        EventChannel.AddListener(Open);
    }

    private void OnDisable()
    {
        EventChannel.RemoveListener(Open);
    }
    //调用open使对象消失
    void Open()
    {
        Destroy(gameObject);
    }
}
