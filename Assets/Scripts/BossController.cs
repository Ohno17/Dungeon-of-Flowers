using System;
using UnityEngine;
using UnityEngine.Tilemaps;

public class BossController : MonoBehaviour
{
    public GridMover mover;
    
    [SerializeField] private GridMover target;
    [SerializeField] private float moveTime = 1f;
    [SerializeField] private Tilemap tilemap;
    [SerializeField] private Tile tileToReplace;
    [SerializeField] private Tile tileToReplaceWith;
    private float moveTimer = 0f;

    void Start()
    {
        GameManager.ChangeRoomEvent += ChangeRoom;
        GameManager.PuzzleResetEvent += PuzzleReset;
    }

    void OnEnable()
    {
        tilemap.SwapTile(tileToReplace, tileToReplaceWith);
    }

    void Update()
    {
        moveTimer += Time.deltaTime;
        bool isInRoomOfTarget = GameUtils.TileRoomPosition(mover.gridPosition) == GameUtils.TileRoomPosition(target.gridPosition);
        if (moveTimer >= (isInRoomOfTarget ? moveTime : 0.15f))
        {
            moveTimer = 0;
            mover.Move(Sign(target.gridPosition - mover.gridPosition));
        }

        MusicManager.ShouldNotPlay();
    }

    void OnDisable()
    {
        tilemap.SwapTile(tileToReplaceWith, tileToReplace);
    }

    private void PuzzleReset(object sender)
    {
        mover.ResetPosition();
        moveTimer = 0;
    }

    private void ChangeRoom(object sender, Vector3Int newRoomPosition)
    {
        if (Vector3Int.Distance(mover.gridPosition, target.gridPosition) > 19)
            mover.initalPosition = mover.gridPosition;
    }

    Vector3Int Sign(Vector3Int vector)
    {
        return new Vector3Int(
            vector.x == 0 ? 0 : (vector.x > 0 ? 1 : -1),
            vector.y == 0 ? 0 : (vector.y > 0 ? 1 : -1),
            vector.z == 0 ? 0 : (vector.z > 0 ? 1 : -1)
        );
    }
}
