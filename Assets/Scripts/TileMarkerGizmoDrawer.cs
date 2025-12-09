using UnityEngine;
using UnityEngine.Tilemaps;

public class TileMarkerGizmoDrawer : MonoBehaviour
{
    [SerializeField] private Color color = Color.brown;
    [SerializeField] private Tilemap tilemap;
    [SerializeField] private Tile tileType;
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
    }
}