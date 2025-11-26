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

    void Update()
    {
        if (Input.GetKey(KeyCode.LeftShift)) PlayerController.moveDistance = SPEEDY_MULTIPLIER;
        else PlayerController.moveDistance = 1;
    }

    public void OnEnable()
    {
        
    }

    public void OnDisable()
    {
        
    }

    public static bool CanSkip(Tile type)
    {
        return skippable.Contains(type);
    }
}
