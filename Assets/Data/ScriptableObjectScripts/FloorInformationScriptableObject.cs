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
    [System.Serializable] public class SceneChangeExit
    {
        public string scene;
        public TileZone zone;
    }
    [System.Serializable] public class SceneChangeSpawn
    {
        public string previous;
        public Vector3Int point;
    }
    [System.Serializable] public class TriggerZone
    {
        public string gameObjectName;
        public TileZone zone;
    }
    public List<SceneChangeExit> exits;
    public List<SceneChangeSpawn> spawns;
    public List<TriggerZone> triggers;
    public TilesScriptableObject tileInformation;

    public Vector3Int GetSceneChangeSpawnPosition(string previous)
    {
        foreach (SceneChangeSpawn spawn in spawns)
        {
            if (spawn.previous == previous) return spawn.point;
        }
        return Vector3Int.zero;
    }
}
