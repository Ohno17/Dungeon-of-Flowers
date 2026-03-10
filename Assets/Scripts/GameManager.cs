using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

public class GameManager : MonoBehaviour
{
    private static GameManager instance;

    public delegate void ChangeGameStateEventHandler(GameState oldState);
    public static event ChangeGameStateEventHandler ChangeGameStateEvent;
    public delegate void ChangeRoomEventHandler(object sender, Vector3Int newRoomPosition);
    public static event ChangeRoomEventHandler ChangeRoomEvent;
    public delegate void PuzzleResetEventHandler(object sender);
    public static event PuzzleResetEventHandler PuzzleResetEvent;
    public delegate void ChangeLevelEventHandler(string oldLevel);
    public static event ChangeLevelEventHandler ChangeLevelEvent;

    // global static data
    public static string level;
    public static Tilemap currentTilemap;
    public static FloorInformationScriptableObject floorInformation;
    public static GameState state = GameState.GAME;
    public static float sessionTime = 0;
    public enum GameState
    {
        GAME,
        PAUSE
    };

    [SerializeField] private PauseMenuManager pauseMenu;
    [SerializeField] private InputAction gameResetAction;
    private static string lastLevel = "";
    private Vector3Int lastRoomPosition;
    private Vector3Int roomPosition;
    private InputSystem_Actions inputActions;

    void Awake()
    {
        if (instance != null) 
        {
            Destroy(this);
            return;
        }

        instance = this;
        level = SaveManager.currentSaveData.level;
        lastLevel = "";
        sessionTime = 0;
        currentTilemap = null;
        floorInformation = null;

        if (instance == null) Debug.LogError("GameManager not created fully.");
        else ChangeFloor(level);
    }

    // Start is called before the first frame update
    void Start()
    {
        PlayerController.AfterMoveEvent += AfterMove;
        roomPosition = Vector3Int.zero;

        inputActions = new InputSystem_Actions();
        inputActions.Enable();

        inputActions.UI.Disable();

        Cursor.visible = false;
        state = GameState.GAME;
    }

    // Update is called once per frame
    void Update()
    {
        if (inputActions.Game.Reset.WasPressedThisFrame()) PuzzleResetEvent?.Invoke(this);
        if (inputActions.Game.Pause.WasPressedThisFrame())
        {
            GameState oldState = state;
            if (state == GameState.GAME)
            {
                state = GameState.PAUSE;
                Time.timeScale = 0;
                pauseMenu.OpenPauseMenu();
            }
            else
            {
                state = GameState.GAME;
                Time.timeScale = 1;
                pauseMenu.ClosePauseMenu();
            }
            ChangeGameStateEvent?.Invoke(oldState);
        }

        sessionTime += Time.deltaTime;
        if (sessionTime > 30) SaveGame();
    }

    void OnDestroy()
    {
        PlayerController.AfterMoveEvent -= AfterMove;

        // exists only if fully loaded scene
        if (inputActions != null)
        {
            inputActions.Disable();
            SaveGame();

            inputActions.Dispose();
            inputActions = null;
        }
    }

    void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus && state != GameState.PAUSE)
        {
            state = GameState.PAUSE;
            Time.timeScale = 0;
            pauseMenu.OpenPauseMenu();
        }
    }

    void OnApplicationQuit()
    {
        if (sessionTime > 0) SaveGame();
    }

    void AfterMove(object sender, Vector3Int newPosition)
    {
        foreach (FloorInformationScriptableObject.SceneChangeExit exit in floorInformation.exits)
        {
            if (exit.zone.IsWithinBounds(newPosition))
            {
                ChangeFloor(exit.scene);
                return;
            }
        }

        lastRoomPosition = roomPosition;
        roomPosition = GameUtils.TileRoomPosition(newPosition);
        if (roomPosition != lastRoomPosition)
        {
            ChangeRoomEvent?.Invoke(this, roomPosition);
        }
    }

    public static void ChangeFloor(string name)
    {
        PlayerController.canMove = false;
        instance.StartCoroutine(BeginChangeLevel(name));
    }

    static IEnumerator BeginChangeLevel(string name)
    {
        TransitionController.SetTarget(TransitionController.COVER);

        while (!TransitionController.ReachedTarget())
            yield return null;
        
        if (level != name)
        {
            AsyncOperation unloadSceneOperation = SceneManager.UnloadSceneAsync(level);
            unloadSceneOperation.completed += (operation) =>
            {
                AsyncOperation loadSceneOperation = SceneManager.LoadSceneAsync(name, LoadSceneMode.Additive);
                loadSceneOperation.completed += FinishChangeLevel;  
            };

            lastLevel = level;
            level = name;
        }
        else
        {
            AsyncOperation loadSceneOperation = SceneManager.LoadSceneAsync(name, LoadSceneMode.Additive);
            loadSceneOperation.completed += FinishChangeLevel;
        }
    }

    static void FinishChangeLevel(AsyncOperation operation)
    {
        // Take care of new level information
        FloorInformationHolder floorInfoHolder = GameObject.FindGameObjectWithTag(GameUtils.TILEMAP_TAG).GetComponent<FloorInformationHolder>();
        floorInformation = floorInfoHolder.floorInformation;

        currentTilemap = floorInfoHolder.tilemap;
        SaveManager.currentSaveData.ApplyOverrideTiles(currentTilemap);

        ChangeLevelEvent?.Invoke(lastLevel);

        // Setup start room
        Vector3Int roomPosition = floorInformation.GetSceneChangeSpawnPosition(lastLevel);
        ChangeRoomEvent?.Invoke(instance, roomPosition);

        // Finish
        PlayerController.canMove = true;
        TransitionController.SetTarget(TransitionController.CLEAR);
        SaveGame();
    }

    public static void SaveGame()
    {
        SaveManager.SaveData(sessionTime);
        sessionTime = 0;
    }

    public static void MainMenu()
    {
        SaveGame();
        instance.StartCoroutine(FinishMainMenu());
    }

    static IEnumerator FinishMainMenu()
    {
        TransitionController.SetTarget(TransitionController.COVER);

        while (!TransitionController.ReachedTarget())
            yield return null;
        
        SceneManager.LoadScene(GameUtils.MAIN_MENU_SCENE);
    }
}
