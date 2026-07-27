using System.Collections;
using UnityEngine;

public class BlackSphere : MonoBehaviour
{
    [SerializeField]VoidEventChannel EventChannel;

    [SerializeField] float destroyTime;

    //如果被碰撞，则尝试获取PlayerController组件
    void OnCollisionEnter(Collision other)
    {
        if(other.gameObject.TryGetComponent(out PlayerController player))
        {
            player.OnDefeated();
        }
    }

     private void OnEnable()
    {
        EventChannel.AddListener(Destroy);
    }

    private void OnDisable()
    {
        EventChannel.RemoveListener(Destroy);
    }
    //调用open使对象消失
    void Destroy()
    {
        StartCoroutine(TimeDestroy(destroyTime));
    }
    
    IEnumerator TimeDestroy(float time)
    {
        yield return new WaitForSeconds(time);
        Destroy(gameObject);

    }


}
