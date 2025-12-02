using UnityEngine;
using UnityEngine.Tilemaps;

public class PlayerController : MonoBehaviour
{
    public delegate void AfterMoveEventHandler(object sender, Vector3Int newPosition);
    public static event AfterMoveEventHandler AfterMoveEvent;

    public static int moveDistance = 1;
    public float holdDelay = 0.5f;
    public float repeatRate = 0.13f;

    [SerializeField] private GridMover mover;
    [SerializeField] private Tilemap tilemap;
    private float nextMoveTime = 0f;
    private bool isHolding = false;
    private KeyCode currentKey;

    void Start()
    {
        GameManager.ChangeRoomEvent += ChangeRoom;
        GameManager.PuzzleResetEvent += PuzzleReset;
    }

    void Update()
    {
        // No tool equipped, using the speedboots, or not using a tool means it is ok to move
        if (ToolManager.equipped == null || SpeedbootsController.isActive || !Input.GetKey(KeyCode.LeftShift))
        {
            if (Input.GetKeyDown(KeyCode.A)) StartHold(KeyCode.A);
            if (Input.GetKeyDown(KeyCode.D)) StartHold(KeyCode.D);
            if (Input.GetKeyDown(KeyCode.W)) StartHold(KeyCode.W);
            if (Input.GetKeyDown(KeyCode.S)) StartHold(KeyCode.S);
        }

        if (Input.GetKeyUp(KeyCode.A)) StopHold(KeyCode.A);
        if (Input.GetKeyUp(KeyCode.D)) StopHold(KeyCode.D);
        if (Input.GetKeyUp(KeyCode.W)) StopHold(KeyCode.W);
        if (Input.GetKeyUp(KeyCode.S)) StopHold(KeyCode.S);

        // If not using the speedboots and the shift key is pressed on another tool, then stop moving
        if (!SpeedbootsController.isActive && Input.GetKeyDown(KeyCode.LeftShift) && ToolManager.equipped != null) StopHold(currentKey);

        if (isHolding && Time.time >= nextMoveTime)
        {
            PerformMove(currentKey);
            nextMoveTime = Time.time + repeatRate;
        }
    }

    void OnDestroy()
    {
        GameManager.ChangeRoomEvent -= ChangeRoom;
        GameManager.PuzzleResetEvent -= PuzzleReset;
    }

    void ChangeRoom(object sender, Vector3Int newRoomPosition)
    {
        mover.initalPosition = mover.gridPosition;
    }

    void PuzzleReset(object sender)
    {
        mover.ResetPosition();
    }

    void StartHold(KeyCode key)
    {
        PerformMove(key);
        isHolding = true;
        currentKey = key;
        nextMoveTime = Time.time + holdDelay;
    }

    void StopHold(KeyCode key)
    {
        if (currentKey == key)
            isHolding = false;
    }

    void PerformMove(KeyCode key)
    {
        if (key == KeyCode.A) TryMove(Vector3Int.left * moveDistance);
        if (key == KeyCode.D) TryMove(Vector3Int.right * moveDistance);
        if (key == KeyCode.W) TryMove(Vector3Int.up * moveDistance);
        if (key == KeyCode.S) TryMove(Vector3Int.down * moveDistance);
    }

    bool TryMove(Vector3Int direction)
    {
        if (direction.magnitude == 0) return true;
        
        Vector3Int newPosition = mover.gridPosition + direction;
        Vector3Int skippedPosition = mover.gridPosition + (direction / SpeedbootsController.SPEEDY_MULTIPLIER);
        if (tilemap.GetColliderType(newPosition) != Tile.ColliderType.None) return false;

        if (direction.magnitude == SpeedbootsController.SPEEDY_MULTIPLIER)
        {
            Tile tile = (Tile)tilemap.GetTile(skippedPosition);
            if (!SpeedbootsController.CanSkip(tile)) return false;
        }

        foreach (GameObject gameObject in GameObject.FindGameObjectsWithTag(GameUtils.BOX_TAG))
        {
            BoxController box = gameObject.GetComponent<BoxController>();

            if (direction.magnitude == SpeedbootsController.SPEEDY_MULTIPLIER)
            {
                if (box.mover.gridPosition == skippedPosition) return false;
            }

            if (box.mover.gridPosition == newPosition)
            {
                if (box.TryMove(direction)) break;
                else return false;
            }
        }

        mover.Move(direction);
        AfterMoveEvent?.Invoke(this, newPosition);
        return true;
    }
}
