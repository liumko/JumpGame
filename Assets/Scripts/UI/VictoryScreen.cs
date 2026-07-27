using System;
using UnityEngine;
using UnityEngine.UI;

public class VictoryScreen : MonoBehaviour
{
    [SerializeField] StringEventChannel clearTimeText;
    [SerializeField] VoidEventChannel Victory;
    [SerializeField] Button nextLevelButton;
    [SerializeField] Text clearTimer;
    private void OnEnable()
    {
        Victory.AddListener(ShowUI);
        nextLevelButton.onClick.AddListener(SceneLoder.LoadNextScene);
        clearTimeText.AddListener(SetTimeText);
    }

   

    private void OnDisable()
    {
        Victory.RemoveListener(ShowUI);
        nextLevelButton.onClick.RemoveListener(SceneLoder.LoadNextScene);
        clearTimeText.RemoveListener(SetTimeText);
    
    }
    void ShowUI()
    {
        GetComponent<Canvas>().enabled = true;
        GetComponent<Animator>().enabled = true;
        Cursor.lockState=CursorLockMode.None;
    }
    private void SetTimeText(string obj)
    {
       clearTimer.text=obj;
    }
}
