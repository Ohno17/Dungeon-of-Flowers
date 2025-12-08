using UnityEngine;
using UnityEngine.Tilemaps;

public class BoxController : MonoBehaviour
{
    public delegate void AfterMoveEventHandler(object sender, Vector3Int newPosition);
    public static event AfterMoveEventHandler AfterMoveEvent;

    public static float SPREAD_TIME = 1;
    public GridMover mover;

    [SerializeField] private Tile meltedType;
    [SerializeField] private Tile meltableTile;
    [SerializeField] private BoxCollider2D boxCollider;
    [SerializeField] private SpriteRenderer spriteRenderer;
    private Tilemap tilemap;
    private bool burning = false;
    private float burningTimer = 0;

    void Start()
    {
        GameManager.PuzzleResetEvent += PuzzleReset;
        GameManager.ChangeRoomEvent += ChangeRoom;
        tilemap = GameObject.FindGameObjectWithTag(GameUtils.TILEMAP_TAG).GetComponent<Tilemap>();
    }

    void Update()
    {
        if (burning)
        {
            burningTimer += Time.deltaTime;
            if (burningTimer >= SPREAD_TIME)
            {
                burningTimer = 0;
                foreach (GameObject gameObject in GameObject.FindGameObjectsWithTag(GameUtils.BOX_TAG))
                {
                    BoxController box = gameObject.GetComponent<BoxController>();
                    if ((box.mover.gridPosition - this.mover.gridPosition).magnitude <= 1)
                    {
                        box.SetBurning(true);
                    }
                }

                TryMeltIce(Vector3Int.up);
                TryMeltIce(Vector3Int.down);
                TryMeltIce(Vector3Int.left);
                TryMeltIce(Vector3Int.right);
            }
        }
    }

    void OnDestroy()
    {
        GameManager.PuzzleResetEvent -= PuzzleReset;
        GameManager.ChangeRoomEvent -= ChangeRoom;
    }

    void ChangeRoom(object sender, Vector3Int newRoomPosition)
    {
        if (!gameObject.activeSelf) return;
        if (GameUtils.TileRoomPosition(mover.gridPosition) != newRoomPosition) BoxManager.ReleaseBox(gameObject);
    }

    void PuzzleReset(object sender)
    {
        burning = false;
        spriteRenderer.material.SetFloat("_Intensity", 0);
        mover.ResetPosition();
    }

    void TryMeltIce(Vector3Int direction)
    {
        Tile tile = (Tile)tilemap.GetTile(mover.gridPosition + direction);
        if (tile == meltableTile) tilemap.SetTile(mover.gridPosition + direction, meltedType);
    }

    public void SetBurning(bool burning)
    {
        this.burning = burning;
        spriteRenderer.material.SetFloat("_Intensity", burning ? 1 : 0);
    }
    
    public bool TryMove(Vector3Int direction)
    {
        Vector3Int newPosition = mover.gridPosition + direction;

        // If a wall is in the way
        if (tilemap.GetColliderType(newPosition) != Tile.ColliderType.None) return false;

        // If another box is in the way
        foreach (GameObject gameObject in GameObject.FindGameObjectsWithTag(GameUtils.BOX_TAG))
        {
            BoxController box = gameObject.GetComponent<BoxController>();
            if (box.mover.gridPosition == newPosition) return false;
        }

        // If box will leave room as a result of this
        if (GameUtils.TileRoomPosition(mover.gridPosition) != GameUtils.TileRoomPosition(newPosition)) return false;

        mover.Move(direction);
        AfterMoveEvent?.Invoke(this, newPosition);
        return true;
    }
}
