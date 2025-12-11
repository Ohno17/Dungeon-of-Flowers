using UnityEngine;
using UnityEngine.Tilemaps;

public class PushableController : MonoBehaviour
{
    public GridMover mover;
    public Tilemap tilemap;

    virtual protected void Start()
    {
        GameManager.PuzzleResetEvent += PuzzleReset;
        tilemap = GameObject.FindGameObjectWithTag(GameUtils.TILEMAP_TAG).GetComponent<Tilemap>();
    }

    virtual protected void OnDestroy()
    {
        GameManager.PuzzleResetEvent -= PuzzleReset;
    }

    virtual protected void PuzzleReset(object sender)
    {
        mover.ResetPosition();
    }
    
    virtual public bool TryMove(Vector3Int direction)
    {
        Vector3Int newPosition = mover.gridPosition + direction;

        // If a wall is in the way
        if (tilemap.GetColliderType(newPosition) != Tile.ColliderType.None) return false;

        // If another pushable is in the way
        foreach (GameObject gameObject in GameObject.FindGameObjectsWithTag(GameUtils.PUSHABLE_TAG))
        {
            PushableController pushable = gameObject.GetComponent<PushableController>();
            if (pushable.mover.gridPosition == newPosition) return false;
        }

        // If pushable will leave room as a result of this
        if (GameUtils.TileRoomPosition(mover.gridPosition) != GameUtils.TileRoomPosition(newPosition)) return false;

        mover.Move(direction);
        return true;
    }
}
