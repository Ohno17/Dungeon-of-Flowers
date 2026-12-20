using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

public class SaveManager : MonoBehaviour
{
    public static FileData currentSaveData = new();
    public static List<FileData> allSaveDatas = new();
    [System.Serializable] public class TileOverridesData
    {
        public List<Vector3Int> positions = new();
        public List<string> tiles = new();
        public void SetTileAtPosition(Vector3Int position, Tile tile)
        {
            positions.Add(position);
            tiles.Add(tileSerializedNamesStatic[tile]);
        }
        public List<KeyValuePair<Vector3Int, Tile>> ToPairs()
        {
            List<KeyValuePair<Vector3Int, Tile>> pairs = new();
            for (int i = 0; i < positions.Count(); i++)
            {
                pairs.Add(new(positions[i], reverseTileSerializedNames[tiles[i]]));
            }
            return pairs;
        }
    }
    [System.Serializable] public class FloorData
    {
        public string name;
        public TileOverridesData tileOverrides = new();
        public int flowers = 0;
        public int maxFlowers = -1;
    }
    [System.Serializable] public class FileData
    {
        // Default values
        public int version = -1;
        public List<FloorData> floorData = new();
        public bool firewandUnlocked = false;
        public bool firewandUpgraded = false;
        public bool speedbootsUnlocked = false;
        public bool lyreUnlocked = false;
        public bool blastSpellUnlocked = false;

        public bool wakeUpCutscene = false;
        public bool outskirtsFirstEnemyArena = false;
        public bool outskirtsSecondEnemyArena = false;
        public bool outskirtsThirdEnemyArena = false;
        public bool parryTutorial = false;
        public bool basementFirstEnemyArena = false;
        public bool basementSecondEnemyArena = false;
        public bool ghostBoss = false;
        public bool lampreyBoss = false;
        public bool lampreyBossArena = false;
        public bool lampreyBossArenaLong = false;
        public bool midBoss = false;

        public string level = GameUtils.FIRST_LEVEL_SCENE;
        public float playTime = 0;
        public string name = "New Save";

        bool HasFloorData()
        {
            foreach (FloorData data in floorData)
            {
                if (GameManager.level == data.name) return true;
            }
            return false;
        }

        FloorData EnsureFloorData()
        {
            foreach (FloorData data in floorData)
            {
                if (GameManager.level == data.name) return data;
            }

            FloorData newData = new()
            {
                name = GameManager.level
            };

            floorData.Add(newData);
            return newData;
        }

        public void AddFlowers(int num)
        {
            FloorData data = EnsureFloorData();
            data.flowers += num;
        }

        public bool HasMaxFlowers()
        {
            FloorData data = EnsureFloorData();
            return data.maxFlowers > -1;
        }

        public void SetMaxFlowers(int num)
        {
            FloorData data = EnsureFloorData();
            if (num >= data.maxFlowers)
                data.maxFlowers = num;
        }

        public void SetOverrideTile(Vector3Int position, Tile tile)
        {
            FloorData data = EnsureFloorData();
            data.tileOverrides.SetTileAtPosition(position, tile);
        }

        public void ApplyOverrideTiles(Tilemap tilemap)
        {
            if (HasFloorData())
            {
                FloorData data = EnsureFloorData();
                foreach (KeyValuePair<Vector3Int, Tile> overrideTile in data.tileOverrides.ToPairs())
                {
                    tilemap.SetTile(overrideTile.Key, overrideTile.Value);
                }
                if (CompletedFloor()) tilemap.SwapTile(GameManager.floorInformation.tileInformation.decorationType, GameManager.floorInformation.tileInformation.decorationBloomedType);
            }
        }

        public string GetCurrentFlowersString()
        {
            FloorData data = EnsureFloorData();
            return data.flowers.ToString() + "/" + data.maxFlowers.ToString();
        }

        public int GetOverallFlowers()
        {
            int currentSum = 0;
            foreach (FloorData floor in floorData)
            {
                currentSum += floor.flowers;
            }
            return currentSum;
        }

        public string GetOverallFlowersString()
        {
            int currentSum = 0;
            int maxSum = 0;
            foreach (FloorData floor in floorData)
            {
                currentSum += floor.flowers;
                maxSum += floor.maxFlowers;
            }
            maxSum = 41; // TODO: Count in floors not visited yet too
            return currentSum.ToString() + "/" + maxSum.ToString();
        }

        public bool CompletedFloor()
        {
            FloorData data = EnsureFloorData();
            return data.flowers == data.maxFlowers;
        }
    }

    [Header("Tile Serialization Pairs")]
    [SerializeField] private List<Tile> tiles;
    [SerializeField] private List<string> names;
    private static bool completedSetup = false;
    private static readonly Dictionary<Tile, string> tileSerializedNamesStatic = new();
    private static Dictionary<string, Tile> reverseTileSerializedNames;

    void Awake()
    {
        if (completedSetup) return;

        Directory.CreateDirectory(GetSaveFolderPath());

        for (int i = 0; i < tiles.Count(); i++)
        {
            tileSerializedNamesStatic.Add(tiles[i], names[i]);
        }
        reverseTileSerializedNames = tileSerializedNamesStatic.ToDictionary((i) => i.Value, (i) => i.Key);

        completedSetup = true;
    }

    public static bool DoesFileExist(string name)
    {
        return File.Exists(GetSaveFilePath(name));
    }

    public static string GetSaveFolderPath()
    {
        return Path.Combine(Application.persistentDataPath, "saves");
    }

    public static string GetSaveFilePath(string name)
    {
        return Path.Combine(GetSaveFolderPath(), name + ".json");
    }

    public static FileData CreateData(string name)
    {
        currentSaveData = new()
        {
            name = name
        };
        File.WriteAllText(GetSaveFilePath(name), JsonUtility.ToJson(currentSaveData));
        return currentSaveData;
    }

    public static void SaveData(float timeSinceLastSave)
    {
        currentSaveData.version = GameUtils.SAVE_FILE_VERSION;
        
        currentSaveData.level = GameManager.level;
        currentSaveData.firewandUnlocked = FirewandController.available;
        currentSaveData.speedbootsUnlocked = SpeedbootsController.available;
        currentSaveData.lyreUnlocked = LyreController.available;
        currentSaveData.playTime += timeSinceLastSave;
        
        string filePath = GetSaveFilePath(currentSaveData.name);
        File.WriteAllText(filePath, JsonUtility.ToJson(currentSaveData));
    }
}
