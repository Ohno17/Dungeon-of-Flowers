using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class PauseMenuManager : MonoBehaviour
{
    [SerializeField] private GameObject pauseFirstFocus;

    IEnumerator SetSelectedAfterFrames(GameObject obj)
    {
        yield return null;
        EventSystem.current.SetSelectedGameObject(null);
        yield return null;
        EventSystem.current.SetSelectedGameObject(obj);
    }

    void Awake()
    {
        gameObject.SetActive(false);
    }

    public void OpenPauseMenu()
    {
        gameObject.SetActive(true);
        GameManager.inputActions.UI.Enable();
        GameManager.inputActions.Player.Disable();

        Cursor.visible = true;

        StartCoroutine(SetSelectedAfterFrames(pauseFirstFocus));
    }

    public void ClosePauseMenu()
    {
        gameObject.SetActive(false);
        GameManager.inputActions.UI.Disable();
        GameManager.inputActions.Player.Enable();
        
        Cursor.visible = false;

        GameManager.state = GameManager.GameState.GAME;
        Time.timeScale = 1;
    }

    public void ReturnToMainMenu()
    {
        GameManager.MainMenu();
    }
}
