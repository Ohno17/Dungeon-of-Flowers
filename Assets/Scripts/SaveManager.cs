using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class SaveManager : MonoBehaviour
{
    public static SaveData currentSaveData = new();
    [Serializable] public class FloorData
    {
        public Dictionary<Vector3Int, Tile> tileOverrides = new();
        public int flowers = 0;
        public int maxFlowers = 0;
    }
    [Serializable] public class SaveData
    {
        public Dictionary<int, FloorData> floorData = new();
    }

    [SerializeField] private Tile dotsType;
    [SerializeField] private Tile flowerType;
    private static Tile dotsTypeStatic;
    private static Tile flowerTypeStatic;

    void Awake()
    {
        dotsTypeStatic = dotsType;
        flowerTypeStatic = flowerType;
    }

    public static void AddFlowers(int num)
    {
        if (!currentSaveData.floorData.ContainsKey(GameManager.floor))
            currentSaveData.floorData[GameManager.floor] = new();
        currentSaveData.floorData[GameManager.floor].flowers += num;
    }

    public static void SetMaxFlowers(int num)
    {
        if (!currentSaveData.floorData.ContainsKey(GameManager.floor))
            currentSaveData.floorData[GameManager.floor] = new();
        if (num >= currentSaveData.floorData[GameManager.floor].maxFlowers)
            currentSaveData.floorData[GameManager.floor].maxFlowers = num;
    }

    public static void SetOverrideTile(Vector3Int position, Tile tile)
    {
        if (!currentSaveData.floorData.ContainsKey(GameManager.floor))
            currentSaveData.floorData[GameManager.floor] = new();
        currentSaveData.floorData[GameManager.floor].tileOverrides[position] = tile;
    }

    public static void ApplyOverrideTiles(Tilemap tilemap)
    {
        if (currentSaveData.floorData.ContainsKey(GameManager.floor))
        {
            foreach (var overrideTile in currentSaveData.floorData[GameManager.floor].tileOverrides)
            {
                tilemap.SetTile(overrideTile.Key, overrideTile.Value);
            }
            if (CompletedFloor()) tilemap.SwapTile(dotsTypeStatic, flowerTypeStatic);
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
            currentSum += floorData.Value.flowers;
            maxSum += floorData.Value.maxFlowers;
        }
        return currentSum.ToString() + "/" + maxSum.ToString();
    }

    public static bool CompletedFloor()
    {
        return currentSaveData.floorData[GameManager.floor].flowers == currentSaveData.floorData[GameManager.floor].maxFlowers;
    }
}
