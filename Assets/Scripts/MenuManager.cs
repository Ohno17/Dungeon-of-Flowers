using UnityEngine;
using UnityEngine.EventSystems;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private GameObject firstButton;
    private AsyncOperation loadSceneOperation;

    void Start()
    {
        EventSystem.current.SetSelectedGameObject(firstButton);
        loadSceneOperation = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("MainScene");
        loadSceneOperation.allowSceneActivation = false;
    }
    
    public void StartGame()
    {
        loadSceneOperation.allowSceneActivation = true;
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
