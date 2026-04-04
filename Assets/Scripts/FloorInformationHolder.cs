using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

public class FloorInformationHolder : MonoBehaviour
{
    public FloorInformationScriptableObject floorInformation;
    public Tilemap tilemap;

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
                changeZone.zone.DrawGizmoTile(tilemap);
                Vector3 center = changeZone.zone.GetWorldCenterPoint(tilemap);
                Handles.Label(center + Vector3.back, changeZone.scene, style);
            }
        }

        if (floorInformation.triggers != null)
        {
            Gizmos.color = Color.cyan;
            foreach (var trigger in floorInformation.triggers)
            {
                trigger.zone.DrawGizmoTile(tilemap);
                Vector3 center = trigger.zone.GetWorldCenterPoint(tilemap);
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

        if (floorInformation.contiguousZones != null)
        {
            Gizmos.color = Color.orange;
            foreach (var contiguousZone in floorInformation.contiguousZones)
            {
                contiguousZone.DrawGizmoRoom();
            }
        }

        if (floorInformation.cameraZones != null)
        {
            Gizmos.color = Color.blue;
            foreach (var cameraZone in floorInformation.cameraZones)
            {
                cameraZone.DrawGizmoRoom();
            }
        }

        if (floorInformation.zoomZones != null)
        {
            Gizmos.color = Color.lavenderBlush;
            foreach (var zoomZone in floorInformation.zoomZones)
            {
                zoomZone.zone.DrawGizmoTile(tilemap);
                Gizmos.DrawWireCube(zoomZone.position, new Vector3(zoomZone.halfVerticalSize * 2 * (16f/9f), zoomZone.halfVerticalSize * 2, 1));
            }
        }
        
        #endif
    }
}
