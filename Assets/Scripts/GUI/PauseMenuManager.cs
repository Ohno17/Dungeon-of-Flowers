using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class PauseMenuManager : MonoBehaviour
{
    [SerializeField] private GameObject pauseFirstFocus;
    private bool wasPlayerEnabled = true;
    private bool wasUIEnabled = false;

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
        wasUIEnabled = GameManager.inputActions.UI.enabled;
        wasPlayerEnabled = GameManager.inputActions.Player.enabled;

        gameObject.SetActive(true);
        GameManager.inputActions.UI.Enable();
        GameManager.inputActions.Player.Disable();

        Cursor.visible = true;

        StartCoroutine(SetSelectedAfterFrames(pauseFirstFocus));
    }

    public void ClosePauseMenu()
    {
        gameObject.SetActive(false);
        if (!wasUIEnabled) GameManager.inputActions.UI.Disable();
        if (wasPlayerEnabled) GameManager.inputActions.Player.Enable();
        
        Cursor.visible = false;

        GameManager.state = GameManager.GameState.GAME;
        Time.timeScale = 1;
    }

    public void ReturnToMainMenu()
    {
        GameManager.MainMenu();
    }
}
