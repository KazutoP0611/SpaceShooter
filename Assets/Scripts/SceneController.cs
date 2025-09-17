using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    [SerializeField] string TitleSceneName;
    [SerializeField] string GameSceneName;

    public void GotoPlayScene()
    {
        SceneManager.LoadSceneAsync(GameSceneName);
    }

    public void GotoTitleScene()
    {
        SceneManager.LoadSceneAsync(TitleSceneName);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        Application.Quit();
#else
        
#endif
    }
}
