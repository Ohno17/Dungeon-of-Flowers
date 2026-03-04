using System.Collections;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

public class GameManager : MonoBehaviour
{
    private static readonly WaitForSeconds waitOneSecond = new(1);

    public delegate void ChangeGameStateEventHandler(GameState oldState);
    public static event ChangeGameStateEventHandler ChangeGameStateEvent;
    public delegate void ChangeRoomEventHandler(object sender, Vector3Int newRoomPosition);
    public static event ChangeRoomEventHandler ChangeRoomEvent;
    public delegate void PuzzleResetEventHandler(object sender);
    public static event PuzzleResetEventHandler PuzzleResetEvent;
    public delegate void ChangeTilemapEventHandler(Tilemap newTilemap, int direction);
    public static event ChangeTilemapEventHandler ChangeTilemapEvent;

    public static int floor = 0;
    public static Tilemap currentTilemap;
    public static GameState state = GameState.GAME;
    public enum GameState
    {
        GAME,
        PAUSE
    };

    [HideInInspector] private Vector3Int roomPosition;

    [SerializeField] private PauseMenuManager pauseMenu;
    [SerializeField] private InputAction gameResetAction;
    private static float sessionTime;
    private static GameManager instance;
    private Vector3Int lastRoomPosition;
    private InputSystem_Actions inputActions;

    void Awake()
    {
        if (instance != null) 
        {
            Destroy(this);
            return;
        }

        instance = this;
        floor = SaveManager.currentSaveData.floor;

        if (instance == null) Debug.LogError("GameManager not created fully.");
        else ChangeFloor(floor);
    }

    // Start is called before the first frame update
    void Start()
    {
        PlayerController.AfterMoveEvent += AfterMove;
        roomPosition = Vector3Int.zero;

        inputActions = new InputSystem_Actions();
        inputActions.Enable();

        inputActions.UI.Disable();
        inputActions.Player.Enable();

        Cursor.visible = false;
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

        sessionTime += Time.unscaledDeltaTime;
        if (sessionTime > 30) SaveGame();
    }

    void OnDestroy()
    {
        PlayerController.AfterMoveEvent -= AfterMove;

        // exists only if fully loaded scene
        if (inputActions != null)
        {
            inputActions?.Disable();
            SaveGame();
        }
    }

    void OnApplicationQuit()
    {
        if (sessionTime > 0) SaveGame();
    }

    void AfterMove(object sender, Vector3Int newPosition)
    {
        lastRoomPosition = roomPosition;
        roomPosition = GameUtils.TileRoomPosition(newPosition);
        if (roomPosition != lastRoomPosition)
        {
            ChangeRoomEvent?.Invoke(this, roomPosition);
        }
    }

    public static void ChangeFloor(int newFloor)
    {
        PlayerController.canMove = false;
        TransitionController.SetTarget(TransitionController.COVER);
        instance.StartCoroutine(WaitForTransitionToLoad(newFloor));
    }

    static IEnumerator WaitForTransitionToLoad(int newFloor)
    {
        while (!TransitionController.ReachedTarget())
            yield return null;

        AsyncOperation unloadSceneOperation = null;
        int dir = 0;
        if (floor != newFloor)
        {
            // Make sure only one floor is loaded at once.
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                Scene scene = SceneManager.GetSceneAt(i);
                if (scene.name != "MainScene")
                {
                    if (scene.name == ("Floor" + (floor + 1))) 
                    {
                        if (unloadSceneOperation == null) unloadSceneOperation = SceneManager.UnloadSceneAsync("Floor" + (floor + 1));
                        else SceneManager.UnloadSceneAsync(scene);
                    }
                    else SceneManager.UnloadSceneAsync(scene);
                }
            }
            dir = newFloor - floor;
            floor = newFloor;
        }

        AsyncOperation loadSceneOperation = LoadFloor(dir);
        if (unloadSceneOperation != null)
        {
            loadSceneOperation.allowSceneActivation = false;
            unloadSceneOperation.completed += (operation) =>
            {
                loadSceneOperation.allowSceneActivation = true;
            };
        }
    }

    static AsyncOperation LoadFloor(int direction)
    {
        AsyncOperation loadSceneOperation = SceneManager.LoadSceneAsync("Floor" + (floor + 1), LoadSceneMode.Additive);
        loadSceneOperation.completed += (operation) =>
        {
            currentTilemap = GameObject.FindGameObjectWithTag(GameUtils.TILEMAP_TAG).GetComponent<Tilemap>();
            SaveManager.currentSaveData.ApplyOverrideTiles(currentTilemap);
            ChangeTilemapEvent?.Invoke(currentTilemap, direction);

            Vector3Int roomPosition = GameUtils.TileRoomPosition(currentTilemap.layoutGrid.WorldToCell(GameObject.FindWithTag(GameUtils.SPAWN_TAG).transform.position));
            ChangeRoomEvent?.Invoke(null, roomPosition);

            PlayerController.canMove = true;
            TransitionController.SetTarget(TransitionController.CLEAR);
            SaveGame();
        };
        return loadSceneOperation;
    }

    public static void ChangeFloorBy(int dir)
    {
        ChangeFloor(floor + dir);
    }

    public static void SaveGame()
    {
        SaveManager.SaveData(sessionTime);
        sessionTime = 0;
    }

    public static void MainMenu()
    {
        SaveGame();
        SceneManager.LoadScene("MainMenu");
    }
}
