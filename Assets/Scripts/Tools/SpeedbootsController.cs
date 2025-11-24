using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class SpeedbootsController : MonoBehaviour, ITool
{
    public static bool available = false;
    public static int SPEEDY_MULTIPLIER = 2;
    public bool Available => available;

    [SerializeField] private List<Tile> skippableTiles = new(); // Workaround to show in inspector.
    private static List<Tile> skippable;
    
    void Awake()
    {
        skippable = skippableTiles;
    }

    public void OnEnable()
    {
        PlayerController.moveDistance = SPEEDY_MULTIPLIER;
    }

    public void OnDisable()
    {
        PlayerController.moveDistance = 1;
    }

    public void Use(Vector3Int direction)
    {
        
    }

    public static bool CanSkip(Tile type)
    {
        return skippable.Contains(type);
    }
}
