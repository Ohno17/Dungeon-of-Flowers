using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class SpeedbootsController : MonoBehaviour, ITool
{
    public TilesScriptableObject tilesData;

    public static bool available = false;
    public bool Available => available;

    public static int SPEEDY_MULTIPLIER = 2;
    public static bool isActive = false;

    private static List<Tile> skippable;
    
    void Awake()
    {
        skippable = tilesData.skippableTiles;
    }

    void Update()
    {
        isActive = Input.GetKey(KeyCode.LeftShift);
        if (Input.GetKey(KeyCode.LeftShift)) PlayerController.moveDistance = SPEEDY_MULTIPLIER;
        else PlayerController.moveDistance = 1;
    }

    void OnDisable()
    {
        isActive = false;
    }

    public static bool CanSkip(Tile type)
    {
        return skippable.Contains(type);
    }
}
