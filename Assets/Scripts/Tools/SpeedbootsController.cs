using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class SpeedbootsController : MonoBehaviour, ITool
{
    public TilesScriptableObject tilesData;
    public bool Available
    {
        get { return available; }
        set
        {
            gameObject.SetActive(value);
            available = value;
        }
    }

    public static int SPEEDY_MULTIPLIER = 2;

    public static bool available = false;
    private static List<Tile> skippable;
    
    void Awake()
    {
        skippable = tilesData.skippableTiles;
    }

    void Update()
    {
        if (GameManager.state == GameManager.GameState.PAUSE) return;
        
        if (GameManager.inputActions.Player.ActivateDash.IsPressed()) PlayerController.moveDistance = SPEEDY_MULTIPLIER;
        else PlayerController.moveDistance = 1;
    }

    public static bool CanSkip(Tile type)
    {
        return skippable.Contains(type);
    }
}
