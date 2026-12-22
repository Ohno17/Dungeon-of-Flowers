using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[System.Serializable] public class Vector3IntZone
{
    public Vector3Int min;
    public Vector3Int max;

    public Vector3IntZone()
    {
        min = Vector3Int.zero;
        max = Vector3Int.zero;
    }

    public Vector3IntZone(Vector3Int a, Vector3Int b)
    {
        min = new Vector3Int(
            Mathf.Min(a.x, b.x),
            Mathf.Min(a.y, b.y),
            Mathf.Min(a.z, b.z)
        );
        max = new Vector3Int(
            Mathf.Max(a.x, b.x),
            Mathf.Max(a.y, b.y),
            Mathf.Max(a.z, b.z)
        );
    }

    public int GetWidth()
    {
        return max.x - min.x + 1;
    }

    public int GetHeight()
    {
        return max.y - min.y + 1;
    }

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

    public void DrawGizmoTile(Tilemap tilemap)
    {
        #if UNITY_EDITOR
        Vector3 center = GetWorldCenterPoint(tilemap);
        Gizmos.DrawWireCube(center, new Vector3(GetWidth(), GetHeight()));
        #endif
    }

    public void DrawGizmoRoom()
    {
        #if UNITY_EDITOR
        Vector3 center =  GameUtils.ROOM_SIZE * (max + min) / 2;
        Gizmos.DrawWireCube(center, new Vector3Int(GetWidth(), GetHeight(), 1) * GameUtils.ROOM_SIZE);
        #endif
    }
}