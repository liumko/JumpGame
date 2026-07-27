using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DefeatScreen : MonoBehaviour
{
    [SerializeField] VoidEventChannel Defeated;
    [SerializeField] AudioClip[] voice;
    //结束时按钮功能
    [SerializeField] Button retryButton;
    [SerializeField] Button quitButton;
    private void OnEnable()
    {
        Defeated.AddListener(ShowUI);
        //添加监听数值
        retryButton.onClick.AddListener(SceneLoder.ReloadScene);
        quitButton.onClick.AddListener(SceneLoder.QuitGame);
    }
    private void OnDisable()
    {
        Defeated.RemoveListener(ShowUI);
        retryButton.onClick.RemoveListener(SceneLoder.ReloadScene);
        quitButton.onClick.RemoveListener(SceneLoder.QuitGame);
    }
    void ShowUI()
    {
        GetComponent<Canvas>().enabled = true;
        GetComponent<Animator>().enabled = true;

        AudioClip retryVoice = voice[Random.Range(0,voice.Length)];
        SoundEffectsPlayer.AudioSource.PlayOneShot(retryVoice);

        Cursor.lockState=CursorLockMode.None;
    }
}
