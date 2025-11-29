using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class SpeedbootsController : MonoBehaviour, ITool
{
    public TilesScriptableObject tilesData;

    public static bool available = true;
    public static int SPEEDY_MULTIPLIER = 2;
    public static bool isActive = false;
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
        isActive = Input.GetKey(KeyCode.LeftShift); // TODO: NOT WORKING FOR SOME REASON??????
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
