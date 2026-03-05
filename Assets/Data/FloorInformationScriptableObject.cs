using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "FloorInformationScriptableObject", menuName = "Scriptable Objects/FloorInformationScriptableObject")]
public class FloorInformationScriptableObject : ScriptableObject
{
    public AudioClip music;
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
    }
    [System.Serializable] public class SceneChangeZone
    {
        public TileZone zone;
        public string scene;
    }
    [System.Serializable] public class SceneChangeSpawn
    {
        public string previousScene;
        public Vector3Int spawnPoint;
    }
    public List<SceneChangeZone> changeZones;
    public List<SceneChangeSpawn> enterPoints;
    public TilesScriptableObject tileInformation;
}
