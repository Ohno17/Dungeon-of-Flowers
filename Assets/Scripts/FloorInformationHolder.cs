using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;
using static FloorInformationScriptableObject;

public class FloorInformationHolder : MonoBehaviour
{
    public FloorInformationScriptableObject floorInformation;
    public Tilemap tilemap;

    // gizmo draw tile zone as a grid of cubes. return the world pos center of the zone
    Vector3 DrawTileZoneGizmo(TileZone zone)
    {
        Gizmos.color = Color.red;
        for (int x = zone.min.x; x <= zone.max.x; x++)
        {
            for (int y = zone.min.y; y <= zone.max.y; y++)
            {
                for (int z = zone.min.z; z <= zone.max.z; z++)
                {
                    Vector3 worldPos = tilemap.GetCellCenterWorld(new Vector3Int(x, y, z));
                    Gizmos.DrawWireCube(worldPos, tilemap.cellSize);
                }
            }
        }

        return (tilemap.GetCellCenterWorld(zone.min) + tilemap.GetCellCenterWorld(zone.max)) / 2;
    }

    void OnDrawGizmos()
    {
        #if UNITY_EDITOR
        
        if (floorInformation == null) return;

        GUIStyle style = new(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter
        };

        if (floorInformation.exits != null)
        {
            Handles.color = Color.red;
            foreach (var changeZone in floorInformation.exits)
            {
                Vector3 center = DrawTileZoneGizmo(changeZone.zone);
                Handles.Label(center + Vector3.back, changeZone.scene, style);
            }
        }

        if (floorInformation.spawns != null)
        {
            Gizmos.color = Color.green;
            Handles.color = Color.green;
            foreach (var enterPoint in floorInformation.spawns)
            {
                Vector3 worldPos = tilemap.GetCellCenterWorld(enterPoint.point);
                Gizmos.DrawWireSphere(worldPos, 1);
                Handles.Label(worldPos + Vector3.back, enterPoint.previous, style);
            }
        }
        
        #endif
    }
}
