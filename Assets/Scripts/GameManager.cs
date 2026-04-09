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
    public static InputSystem_Actions inputActions;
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
    private static string overrideEntrance = "";
    private static bool usingOverrideEntrance = false;
    private Vector3Int lastRoomPosition;
    private Vector3Int roomPosition;

    void Awake()
    {
        instance = this;

        level = SaveManager.currentSaveData.level;
        lastLevel = "";
        sessionTime = 0;
        currentTilemap = null;
        floorInformation = null;
        state = GameState.GAME;

        ChangeFloor(level);
    }

    // Start is called before the first frame update
    void Start()
    {
        PlayerController.AfterMoveEvent += AfterMove;
        roomPosition = Vector3Int.zero;

        inputActions = new InputSystem_Actions();
        inputActions.LoadBindingOverridesFromJson(OptionsManager.currentOptionsData.actionOverrides);
        inputActions.Enable();

        inputActions.Player.Enable();
        inputActions.UI.Disable();

        Time.timeScale = 1;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (inputActions.Player.Reset.WasPressedThisFrame() && PlayerController.canReset)
        {
            PuzzleResetEvent?.Invoke(this);
            // #if UNITY_EDITOR
            // SaveManager.currentSaveData.outskirtsFirstEnemyArena = false;
            // SaveManager.currentSaveData.outskirtsSecondEnemyArena = false;
            // SaveManager.currentSaveData.outskirtsThirdEnemyArena = false;
            // SaveManager.currentSaveData.parryTutorial = false;
            // SaveManager.currentSaveData.ghostBoss = false;
            // SaveManager.currentSaveData.basementFirstEnemyArena = false;
            // SaveManager.currentSaveData.basementSecondEnemyArena = false;
            // SaveManager.currentSaveData.lampreyBoss = false;
            // SaveManager.currentSaveData.lampreyBossArena = false;
            // SaveManager.currentSaveData.lampreyBossArenaLong = false;
            // #endif
        }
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
                Time.timeScale = 1; // TODO: Using pause while dying/cutscene can interrupt delay and re-enable player map, fix later
                pauseMenu.ClosePauseMenu();
            }
            ChangeGameStateEvent?.Invoke(oldState);
        }

        AudioListener.pause = state == GameState.PAUSE;

        sessionTime += Time.deltaTime;
        if (sessionTime > 30) SaveGame();
    }

    void OnDestroy()
    {
        PlayerController.AfterMoveEvent -= AfterMove;

        // do not write save when not fully initalized -> user quits from main menu: start() never called
        if (inputActions != null)
        {
            SaveGame();

            inputActions.Disable();
            inputActions.Dispose();
            inputActions = null;
        }

        instance = null;
    }

    void OnApplicationFocus(bool hasFocus)
    {
        if (!OptionsManager.currentOptionsData.pauseOnUnfocus) return;

        if (!hasFocus && state != GameState.PAUSE)
        {
            state = GameState.PAUSE;
            Time.timeScale = 0;
            pauseMenu.OpenPauseMenu();
        }
    }

    void OnApplicationQuit()
    {
        SaveGame();
    }

    void AfterMove(object sender, Vector3Int newPosition)
    {
        foreach (var exit in floorInformation.exits)
        {
            if (exit.zone.IsWithinBounds(newPosition))
            {
                ChangeFloor(exit.scene);
                return;
            }
        }

        foreach (var trigger in floorInformation.triggers)
        {
            if (trigger.zone.IsWithinBounds(newPosition))
            {
                StartCoroutine(GameObject.Find(trigger.gameObjectName).GetComponent<ITriggerable>().Trigger());
            }
        }

        lastRoomPosition = roomPosition;
        roomPosition = GameUtils.TileRoomPosition(newPosition);
        if (roomPosition != lastRoomPosition)
        {
            ChangeRoomEvent?.Invoke(this, roomPosition);
        }
    }

    public static void ChangeFloorWithEntrance(string name, string entrance)
    {
        overrideEntrance = entrance;
        usingOverrideEntrance = true;
        ChangeFloor(name);
    }

    public static void ChangeFloor(string name)
    {
        usingOverrideEntrance = false;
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

        ChangeLevelEvent?.Invoke(usingOverrideEntrance ? overrideEntrance : lastLevel);

        // Setup start room
        Vector3Int roomPosition = GameUtils.TileRoomPosition(floorInformation.GetSceneChangeSpawnPosition(usingOverrideEntrance ? overrideEntrance : lastLevel));
        ChangeRoomEvent?.Invoke(instance, roomPosition);

        usingOverrideEntrance = false;

        // Finish
        PlayerController.canMove = true;
        instance.StartCoroutine(RevealAfterFrame());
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
        
        Time.timeScale = 1;
        SceneManager.LoadScene(GameUtils.MAIN_MENU_SCENE);
    }

    static IEnumerator RevealAfterFrame()
    {
        yield return null;
        TransitionController.SetTarget(TransitionController.CLEAR);
    }
}
