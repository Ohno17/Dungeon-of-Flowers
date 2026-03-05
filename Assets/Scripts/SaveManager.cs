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
        public TileOverridesData tileOverrides = new();
        public int flowers = 0;
        public int maxFlowers = -1;
    }
    [System.Serializable] public class FileData
    {
        public List<FloorData> floorData = new();
        public bool firewandUnlocked = false;
        public bool speedbootsUnlocked = false;
        public bool lyreUnlocked = false;
        public int floor = 0;
        public float playTime = 0;
        public string name = "New Save";

        void EnsureFloorData()
        {
            if (floorData.Count() - 1 < GameManager.floor)
                floorData.Add(new());
        }

        public void AddFlowers(int num)
        {
            EnsureFloorData();
            floorData[GameManager.floor].flowers += num;
        }

        public bool HasMaxFlowers()
        {
            EnsureFloorData();
            return floorData[GameManager.floor].maxFlowers > -1;
        }

        public void SetMaxFlowers(int num)
        {
            EnsureFloorData();
            if (num >= floorData[GameManager.floor].maxFlowers)
                floorData[GameManager.floor].maxFlowers = num;
        }

        public void SetOverrideTile(Vector3Int position, Tile tile)
        {
            EnsureFloorData();
            floorData[GameManager.floor].tileOverrides.SetTileAtPosition(position, tile);
        }

        public void ApplyOverrideTiles(Tilemap tilemap)
        {
            if (floorData.Count() > GameManager.floor)
            {
                foreach (KeyValuePair<Vector3Int, Tile> overrideTile in floorData[GameManager.floor].tileOverrides.ToPairs())
                {
                    tilemap.SetTile(overrideTile.Key, overrideTile.Value);
                }
                if (CompletedFloor()) tilemap.SwapTile(dotsTypeStatic, flowerTypeStatic);
            }
        }

        public string GetCurrentFlowersString()
        {
            return floorData[GameManager.floor].flowers.ToString() +
                "/" +
                floorData[GameManager.floor].maxFlowers.ToString();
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
            return currentSum.ToString() + "/" + maxSum.ToString();
        }

        public bool CompletedFloor()
        {
            return floorData[GameManager.floor].flowers == floorData[GameManager.floor].maxFlowers;
        }
    }

    [SerializeField] private Tile dotsType;
    [SerializeField] private Tile flowerType;
    [Header("Tile Serialization Pairs")]
    [SerializeField] private List<Tile> tiles;
    [SerializeField] private List<string> names;
    private static bool completedSetup = false;
    private static Tile dotsTypeStatic;
    private static Tile flowerTypeStatic;
    private static readonly Dictionary<Tile, string> tileSerializedNamesStatic = new();
    private static Dictionary<string, Tile> reverseTileSerializedNames;

    void Awake()
    {
        if (completedSetup)
        {
            Destroy(gameObject);
            return;
        }

        dotsTypeStatic = dotsType;
        flowerTypeStatic = flowerType;
        for (int i = 0; i < tiles.Count(); i++)
        {
            tileSerializedNamesStatic.Add(tiles[i], names[i]);
        }
        reverseTileSerializedNames = tileSerializedNamesStatic.ToDictionary((i) => i.Value, (i) => i.Key);

        completedSetup = true;
        Destroy(gameObject);
    }

    public static bool DoesFileExist(string name)
    {
        return File.Exists(GetFilePath(name));
    }

    public static string GetFilePath(string name)
    {
        return Path.Combine(Application.persistentDataPath, name + ".json");
    }

    public static FileData CreateData(string name)
    {
        currentSaveData.name = name;
        string filePath = GetFilePath(name);
        File.WriteAllText(filePath, JsonUtility.ToJson(currentSaveData));
        return currentSaveData;
    }

    public static void SaveData(float timeSinceLastSave)
    {
        currentSaveData.floor = GameManager.floor;
        currentSaveData.firewandUnlocked = FirewandController.available;
        currentSaveData.speedbootsUnlocked = SpeedbootsController.available;
        currentSaveData.lyreUnlocked = LyreController.available;
        currentSaveData.playTime += timeSinceLastSave;
        
        string filePath = GetFilePath(currentSaveData.name);
        File.WriteAllText(filePath, JsonUtility.ToJson(currentSaveData));
    }
}
