using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

public class SpeedbootsController : MonoBehaviour, ITool
{
    public TilesScriptableObject tilesData;

    public static bool available = ToolManager.allUnlocked;
    public bool Available => available;

    public static int SPEEDY_MULTIPLIER = 2;
    public static bool isActive = false;
    
    [SerializeField] private InputAction toolActivateAction;
    private static List<Tile> skippable;
    
    void Awake()
    {
        skippable = tilesData.skippableTiles;
    }

    void Start()
    {
        toolActivateAction.Enable();
    }

    void Update()
    {
        isActive = toolActivateAction.IsPressed();
        if (isActive) PlayerController.moveDistance = SPEEDY_MULTIPLIER;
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
