using UnityEngine;
using UnityEngine.UI;
//计时器ui
public class ClearTimer : MonoBehaviour
{
    [SerializeField]VoidEventChannel levelStartEventChannel;
    [SerializeField]VoidEventChannel levelClearEventChannel;
    [SerializeField] VoidEventChannel DefeatedEventChannel;
    [SerializeField] Text timeText;
    //传入对于时间参考
    [SerializeField] StringEventChannel clearTimeTextEventChannel;

    bool stop=true;
    float clearTime;
    void OnEnable()
    {
        levelStartEventChannel.AddListener(LevelStart);
        levelClearEventChannel.AddListener(LevelClear);
        DefeatedEventChannel.AddListener(HideUI);
    }

    void OnDsable()
    {
        levelStartEventChannel.RemoveListener(LevelStart);
        levelClearEventChannel.RemoveListener(LevelClear);
    }

    private void LevelStart()
    {
        stop=false;
    }
     private void LevelClear()
    {
        HideUI();
        clearTimeTextEventChannel.Broadcast(timeText.text);
    }
    void HideUI()
    {
        stop=true;
    }


    void FixedUpdate()
    {
        if(stop) return;
        clearTime+=Time.fixedDeltaTime;
        timeText.text=System.TimeSpan.FromSeconds(clearTime).ToString(@"mm\:ss\:ff");
        
    }
}
