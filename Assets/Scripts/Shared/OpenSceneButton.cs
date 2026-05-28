using UnityEngine;
using UnityEngine.SceneManagement;

public class OpenSceneButton : MonoBehaviour
{
    [SerializeField] private string sceneName;

    public void OpenScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }
}