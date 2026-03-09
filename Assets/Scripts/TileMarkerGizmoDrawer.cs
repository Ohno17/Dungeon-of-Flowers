using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TileMarkerGizmoDrawer : MonoBehaviour
{
    [SerializeField] private Color color = Color.brown;
    [SerializeField] private Tilemap tilemap;
    [SerializeField] private Tile tileType;
    [Header("Rooms Bounds")]
    [SerializeField] private Vector3Int min = Vector3Int.zero;
    [SerializeField] private Vector3Int max = Vector3Int.zero;
    void OnDrawGizmos()
    {
        Gizmos.color = color;
        foreach (Vector3Int tilePosition in tilemap.cellBounds.allPositionsWithin)
        {
            Tile tile = tilemap.GetTile<Tile>(tilePosition);
            if (tile == tileType)
            {
                Vector3 tileWorldPosition = tilemap.CellToWorld(tilePosition) + new Vector3(0.5f, 0.5f, 0);
                Gizmos.DrawWireCube(tileWorldPosition, new Vector3(0.8f, 0.8f, 0));
            }
        }

        Gizmos.color = Color.white;
        for (int x = min.x; x <= max.x; x++)
        {
            for (int y = min.y; y <= max.y; y++)
            {
                Gizmos.DrawWireCube(
                    new Vector3Int(x * GameUtils.ROOM_WIDTH, y * GameUtils.ROOM_HEIGHT, 1),
                    new Vector3(GameUtils.ROOM_WIDTH, GameUtils.ROOM_HEIGHT, 0)
                );
            }
        }
    }
}