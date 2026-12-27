using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//提供场景互动音效播放功能的方法
public class SoundEffectsPlayer : MonoBehaviour
{
    public static AudioSource AudioSource { get; private set; }

    private void Awake()
    {
        AudioSource = GetComponent<AudioSource>();
        AudioSource.playOnAwake = false;
    }

}
