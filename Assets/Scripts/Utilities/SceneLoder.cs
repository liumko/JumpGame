using UnityEngine;
using UnityEngine.SceneManagement;
//场景切换
public class SceneLoder 
{
    public static void ReloadScene()
    {
        int sceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(sceneIndex);
    }

    internal static void LoadNextScene()
    {
        int sceneIndex = SceneManager.GetActiveScene().buildIndex+1;
        if(sceneIndex>=SceneManager.sceneCount)
        {
            //当场景到头了之后使用新逻辑
            ReloadScene();

            return;
        }
        SceneManager.LoadScene(sceneIndex);
    }

    public static void QuitGame()
    {
    #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying=false;
    #else
        Application.Quit();
    #endif
    }

}
