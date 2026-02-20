using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class PauseMenuManager : MonoBehaviour
{
    [SerializeField] private GameObject pauseFirstFocus;
    
    private InputSystem_Actions inputActions;

    IEnumerator SetSelectedAfterFrames(GameObject obj)
    {
        yield return null;
        EventSystem.current.SetSelectedGameObject(null);
        yield return null;
        EventSystem.current.SetSelectedGameObject(obj);
    }

    void Awake()
    {
        inputActions = new InputSystem_Actions();
        inputActions.Enable();

        gameObject.SetActive(false);
    }

    public void OpenPauseMenu()
    {
        gameObject.SetActive(true);
        inputActions.UI.Enable();
        inputActions.Player.Disable();

        Cursor.visible = true;

        StartCoroutine(SetSelectedAfterFrames(pauseFirstFocus));
    }

    public void ClosePauseMenu()
    {
        gameObject.SetActive(false);
        inputActions.UI.Disable();
        inputActions.Player.Enable();
        
        Cursor.visible = false;

        GameManager.state = GameManager.GameState.GAME;
        Time.timeScale = 1;
    }

    public void ReturnToMainMenu()
    {
        GameManager.MainMenu();
    }
}
