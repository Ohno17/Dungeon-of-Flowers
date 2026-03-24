using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[System.Serializable] public class TileZone
{
    public Vector3Int min;
    public Vector3Int max;

    public bool IsWithinBounds(Vector3Int point)
    {
        return point.x >= min.x && point.x <= max.x &&
            point.y >= min.y && point.y <= max.y &&
            point.z >= min.z && point.z <= max.z;
    }

    public IEnumerable<Vector3Int> GetPositions()
    {
        for (int x = min.x; x <= max.x; x++)
            for (int y = min.y; y <= max.y; y++)
                for (int z = min.z; z <= max.z; z++)
                    yield return new Vector3Int(x, y, z);
    }

    public Vector3 GetWorldCenterPoint(Tilemap tilemap)
    {
        return (tilemap.GetCellCenterWorld(min) + tilemap.GetCellCenterWorld(max)) / 2;
    }

    public void DrawGizmo(Tilemap tilemap)
    {
        #if UNITY_EDITOR

        Vector3 center = GetWorldCenterPoint(tilemap);
        Gizmos.DrawWireCube(center, new Vector3(max.x - min.x + 1, max.y - min.y + 1, 1));

        #endif
    }
}