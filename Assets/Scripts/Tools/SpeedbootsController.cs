using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class SpeedbootsController : MonoBehaviour, ITool
{
    public TilesScriptableObject tilesData;

    public static bool available = false;
    public static int SPEEDY_MULTIPLIER = 2;
    public bool Available => available;

    private static List<Tile> skippable;
    
    void Awake()
    {
        skippable = tilesData.skippableTiles;
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.LeftShift)) PlayerController.moveDistance = SPEEDY_MULTIPLIER;
        else PlayerController.moveDistance = 1;
    }

    public static bool CanSkip(Tile type)
    {
        return skippable.Contains(type);
    }
}
