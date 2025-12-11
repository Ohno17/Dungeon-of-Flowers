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

    void OnEnable()
    {
        tilemap.SwapTile(tileToReplace, tileToReplaceWith);
    }

    void Update()
    {
        moveTimer += Time.deltaTime;
        if (moveTimer >= moveTime)
        {
            moveTimer = 0;
            mover.Move(Sign(target.gridPosition - mover.gridPosition));
        }
    }

    void OnDisable()
    {
        tilemap.SwapTile(tileToReplaceWith, tileToReplace);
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
