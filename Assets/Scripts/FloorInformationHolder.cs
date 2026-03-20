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
        Vector3 center = (tilemap.GetCellCenterWorld(zone.min) + tilemap.GetCellCenterWorld(zone.max)) / 2;
        Gizmos.DrawWireCube(center, new Vector3(zone.max.x - zone.min.x + 1, zone.max.y - zone.min.y + 1, 1));
        return center;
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
            Gizmos.color = Color.red;
            foreach (var changeZone in floorInformation.exits)
            {
                Vector3 center = DrawTileZoneGizmo(changeZone.zone);
                Handles.Label(center + Vector3.back, changeZone.scene, style);
            }
        }

        if (floorInformation.triggers != null)
        {
            Gizmos.color = Color.cyan;
            foreach (var trigger in floorInformation.triggers)
            {
                Vector3 center = DrawTileZoneGizmo(trigger.zone);
                Handles.Label(center + Vector3.back, trigger.gameObjectName, style);
            }
        }

        if (floorInformation.spawns != null)
        {
            Gizmos.color = Color.green;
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
