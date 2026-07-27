using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StarGem : MonoBehaviour
{
    [SerializeField] float resetTime = 3.0f;
    [SerializeField] AudioClip pickUpSFX;
    [SerializeField] ParticleSystem pickUpVFX;


    new Collider collider;
    //渲染组件
    MeshRenderer meshRenderer;
    //协程
    WaitForSeconds waitResetTime;

    private void Awake()
    {
        collider = GetComponent<Collider>();
        meshRenderer=GetComponentInChildren<MeshRenderer>();
        waitResetTime = new WaitForSeconds(resetTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        //获取other上的脚本
        if(other.TryGetComponent<PlayerController>(out PlayerController player))
        {
            player.CanAirJump=true;

            collider.enabled=false;
            meshRenderer.enabled=false;

            //生成拾取音效与特效
            SoundEffectsPlayer.AudioSource.PlayOneShot(pickUpSFX);
            Instantiate(pickUpVFX,transform.position,transform.rotation);

            //隔时间调用，性能较差
            //Invoke(nameof(Reset), resetTime);

            StartCoroutine(ResetCoroutine());

        }
    }

    //重置状态
    private void Reset()
    {
        
        collider.enabled = true;
        meshRenderer.enabled = true;
    }

    IEnumerator ResetCoroutine()
    {
        yield return waitResetTime;

        Reset();
    }
}
