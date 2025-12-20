using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

public class SaveManager : MonoBehaviour
{
    public static SaveData currentSaveData = new();
    [Serializable] public class TileOverridesData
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
    [Serializable] public class FloorData
    {
        public TileOverridesData tileOverrides = new();
        public int flowers = 0;
        public int maxFlowers = 0;
    }
    [Serializable] public class SaveData
    {
        public List<FloorData> floorData = new();
        public bool firewandUnlocked = false;
        public bool speedbootsUnlocked = false;
        public bool lyreUnlocked = false;
        public Vector3Int playerPosition;
        public float playTime;
    }

    [SerializeField] private Tile dotsType;
    [SerializeField] private Tile flowerType;
    [Header("Tile Serialization Pairs")]
    [SerializeField] private List<Tile> tiles;
    [SerializeField] private List<string> names;
    private static Tile dotsTypeStatic;
    private static Tile flowerTypeStatic;
    private static Dictionary<Tile, string> tileSerializedNamesStatic = new();
    private static Dictionary<string, Tile> reverseTileSerializedNames;

    void Awake()
    {
        dotsTypeStatic = dotsType;
        flowerTypeStatic = flowerType;
        for (int i = 0; i < tiles.Count(); i++)
        {
            tileSerializedNamesStatic.Add(tiles[i], names[i]);
        }
        reverseTileSerializedNames = tileSerializedNamesStatic.ToDictionary((i) => i.Value, (i) => i.Key);

        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        
    }

    static void EnsureFloorData()
    {
        if (currentSaveData.floorData.Count() - 1 < GameManager.floor)
            currentSaveData.floorData.Add(new());
    }

    public static void AddFlowers(int num)
    {
        EnsureFloorData();
        currentSaveData.floorData[GameManager.floor].flowers += num;
    }

    public static void SetMaxFlowers(int num)
    {
        EnsureFloorData();
        if (num >= currentSaveData.floorData[GameManager.floor].maxFlowers)
            currentSaveData.floorData[GameManager.floor].maxFlowers = num;
    }

    public static void SetOverrideTile(Vector3Int position, Tile tile)
    {
        EnsureFloorData();
        currentSaveData.floorData[GameManager.floor].tileOverrides.SetTileAtPosition(position, tile);
    }

    public static void ApplyOverrideTiles(Tilemap tilemap)
    {
        Debug.Log(currentSaveData.floorData.Count() > GameManager.floor);
        if (currentSaveData.floorData.Count() > GameManager.floor)
        {
            foreach (KeyValuePair<Vector3Int, Tile> overrideTile in currentSaveData.floorData[GameManager.floor].tileOverrides.ToPairs())
            {
                tilemap.SetTile(overrideTile.Key, overrideTile.Value);
            }
            if (CompletedFloor()) tilemap.SwapTile(dotsTypeStatic, flowerTypeStatic);

            Debug.LogWarning(JsonUtility.ToJson(currentSaveData));
        }
    }

    public static string GetCurrentFlowersString()
    {
        return currentSaveData.floorData[GameManager.floor].flowers.ToString() +
            "/" +
            currentSaveData.floorData[GameManager.floor].maxFlowers.ToString();
    }

    public static string GetOverallFlowersString()
    {
        int currentSum = 0;
        int maxSum = 0;
        foreach (var floorData in currentSaveData.floorData)
        {
            currentSum += floorData.flowers;
            maxSum += floorData.maxFlowers;
        }
        return currentSum.ToString() + "/" + maxSum.ToString();
    }

    public static bool CompletedFloor()
    {
        return currentSaveData.floorData[GameManager.floor].flowers == currentSaveData.floorData[GameManager.floor].maxFlowers;
    }
}
