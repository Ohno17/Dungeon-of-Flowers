using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.Tilemaps;

public class BossController : MonoBehaviour
{
    public GridMover mover;
    [HideInInspector] public static Vector3Int activatedPosition = Vector3Int.zero;
    
    [SerializeField] private PlayerController target;
    [SerializeField] private float moveTime = 1f;
    [SerializeField] private Tile tileToReplace;
    [SerializeField] private Tile tileToReplaceWith;
    [SerializeField] private MusicManager musicManager;
    private float moveTimer = 0f;

    void Awake()
    {
        GameManager.ChangeRoomEvent += ChangeRoom;
        GameManager.PuzzleResetEvent += PuzzleReset;
        GameManager.ChangeTilemapEvent += ChangeTilemap;
    }

    private void ChangeTilemap(Tilemap newTilemap, int direction)
    {
        BossManager.bossActive = false;
        gameObject.SetActive(false);
    }

    void OnEnable()
    {
        Profiler.BeginSample("swapping");
        GameManager.currentTilemap.SwapTile(tileToReplace, tileToReplaceWith);
        Profiler.EndSample();
    }

    void Update()
    {
        moveTimer += Time.deltaTime;
        bool shouldMoveFast = GameUtils.TileRoomPosition(mover.gridPosition) == GameUtils.TileRoomPosition(target.mover.gridPosition);
        bool shouldMoveSlow = Vector3Int.Distance(mover.gridPosition, target.mover.gridPosition) < 5;
        if (moveTimer >= (shouldMoveSlow ? moveTime * 2 : (shouldMoveFast ? moveTime : 0.15f)))
        {
            moveTimer = 0;
            mover.Move(Sign(target.mover.gridPosition - mover.gridPosition));
            if (mover.gridPosition == target.mover.gridPosition)
            {
                target.Teleport(activatedPosition);
                target.mover.initalPosition = activatedPosition;
                BossManager.bossActive = false;
                gameObject.SetActive(false);
            }
        }

        musicManager.ShouldPlayBossMusic();
    }

    void OnDisable()
    {
        GameManager.currentTilemap.SwapTile(tileToReplaceWith, tileToReplace);
    }

    private void PuzzleReset(object sender)
    {
        mover.ResetPosition();
        moveTimer = 0;
    }

    private void ChangeRoom(object sender, Vector3Int newRoomPosition)
    {
        if (Vector3Int.Distance(mover.gridPosition, target.mover.gridPosition) > 19)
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
