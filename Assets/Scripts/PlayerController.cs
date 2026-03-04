using UnityEngine;
using UnityEngine.Tilemaps;

public class PlayerController : MonoBehaviour
{
    public delegate void AfterMoveEventHandler(object sender, Vector3Int newPosition);
    public static event AfterMoveEventHandler AfterMoveEvent;

    public static int moveDistance = 1;
    public static bool canMove = true;
    public float holdDelay = 0.5f;
    public float repeatRate = 0.13f;
    public GridMover mover;

    private InputSystem_Actions inputActions;
    private float nextMoveTime = 0f;
    private bool isHolding = false;
    private Vector3Int currentMoveDirection = Vector3Int.zero; 

    void Awake()
    {
        GameManager.ChangeRoomEvent += ChangeRoom;
        GameManager.PuzzleResetEvent += PuzzleReset;
        GameManager.ChangeTilemapEvent += ChangeTilemap;
    }

    void Start()
    {
        inputActions = new InputSystem_Actions();
        inputActions.Enable();
    }

    void Update()
    {
        bool currentCanMove = canMove && !(
            GameManager.state == GameManager.GameState.PAUSE ||
            inputActions.Player.ActivateTool0.IsPressed() ||
            inputActions.Player.ActivateTool1.IsPressed()
        );

        Vector3Int inputVector = Vector3Int.zero;

        Vector2 controlDirection = inputActions.Player.Directional.ReadValue<Vector2>();
        float h = controlDirection.x;
        float v = controlDirection.y;

        if (Mathf.Abs(h) > 0.2f)
            inputVector = new Vector3Int(Sign(h), 0, 0) * moveDistance;
        else if (Mathf.Abs(v) > 0.2f)
            inputVector = new Vector3Int(0, Sign(v), 0) * moveDistance;

        if (!currentCanMove)
            StopHold();

        if (currentCanMove && inputVector != Vector3Int.zero)
        {
            if (inputVector != currentMoveDirection)
                StartHold(inputVector);
        }
        else if (inputVector == Vector3Int.zero)
            StopHold();

        if (isHolding && Time.time >= nextMoveTime)
        {
            TryMove(currentMoveDirection);
            nextMoveTime = Time.time + repeatRate;
        }
    }

    void OnDestroy()
    {
        GameManager.ChangeRoomEvent -= ChangeRoom;
        GameManager.PuzzleResetEvent -= PuzzleReset;
        GameManager.ChangeTilemapEvent -= ChangeTilemap;
        inputActions?.Disable();
    }

    void ChangeRoom(object sender, Vector3Int newRoomPosition)
    {
        mover.initalPosition = mover.gridPosition;
    }

    void PuzzleReset(object sender)
    {
        mover.ResetPosition();
    }

    void ChangeTilemap(Tilemap newTilemap, int direction)
    {
        PlayerSpawnPosition spawnPositions = GameObject.FindWithTag(GameUtils.SPAWN_TAG).GetComponent<PlayerSpawnPosition>();
        Vector3Int spawnPos = direction >= 0 ? spawnPositions.enterPosition : spawnPositions.returnPosition;

        Teleport(spawnPos);
        mover.initalPosition = spawnPos;
    }

    static int Sign(float number)
    {
        return number < 0 ? -1 : (number > 0 ? 1 : 0);
    }

    void StartHold(Vector3Int direction)
    {
        if (currentMoveDirection != direction || !isHolding)
        {
            TryMove(direction);
        }
        
        isHolding = true;
        currentMoveDirection = direction;
        nextMoveTime = Time.time + holdDelay;
    }

    void StopHold()
    {
        isHolding = false;
        currentMoveDirection = Vector3Int.zero;
    }

    bool TryMove(Vector3Int direction)
    {
        if (!canMove) return false;
        if (direction.magnitude == 0) return true;
        
        Vector3Int newPosition = mover.gridPosition + direction;
        Vector3Int skippedPosition = mover.gridPosition + (direction / SpeedbootsController.SPEEDY_MULTIPLIER);
        if (GameManager.currentTilemap.GetColliderType(newPosition) != Tile.ColliderType.None) return false;

        if (direction.magnitude == SpeedbootsController.SPEEDY_MULTIPLIER)
        {
            Tile tile = (Tile)GameManager.currentTilemap.GetTile(skippedPosition);
            if (!SpeedbootsController.CanSkip(tile)) return false;
        }

        foreach (GameObject gameObject in GameObject.FindGameObjectsWithTag(GameUtils.PUSHABLE_TAG))
        {
            PushableController pushable = gameObject.GetComponent<PushableController>();

            if (direction.magnitude == SpeedbootsController.SPEEDY_MULTIPLIER)
            {
                if (pushable.mover.gridPosition == skippedPosition) return false;
            }

            if (pushable.mover.gridPosition == newPosition)
            {
                if (pushable.TryMove(direction)) break;
                else return false;
            }
        }
        
        mover.Move(direction);
        AfterMoveEvent?.Invoke(this, newPosition);
        return true;
    }

    public void Teleport(Vector3Int position)
    {
        mover.SetPositionAtomic(position);
        AfterMoveEvent?.Invoke(this, position);
    }
}
