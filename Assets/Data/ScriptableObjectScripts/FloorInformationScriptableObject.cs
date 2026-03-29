using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "FloorInformationScriptableObject", menuName = "Scriptable Objects/FloorInformationScriptableObject")]
public class FloorInformationScriptableObject : ScriptableObject
{
    public AudioClip music;
    [System.Serializable] public class SceneChangeExit
    {
        public string scene;
        public Vector3IntZone zone;
    }
    [System.Serializable] public class SceneChangeSpawn
    {
        public string previous;
        public Vector3Int point;
    }
    [System.Serializable] public class TriggerZone
    {
        public string gameObjectName;
        public Vector3IntZone zone;
    }
    public List<SceneChangeExit> exits;
    public List<SceneChangeSpawn> spawns;
    public List<TriggerZone> triggers;
    public List<Vector3IntZone> cameraZones;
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
