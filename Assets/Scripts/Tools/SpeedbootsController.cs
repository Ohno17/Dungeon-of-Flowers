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
            if (value) gameObject.SetActive(true);
            else gameObject.SetActive(false);
            available = value;
        }
    }

    public static int SPEEDY_MULTIPLIER = 2;
    public static bool isActive = false;

    public static bool available = false;
    private InputSystem_Actions inputActions;
    private static List<Tile> skippable;
    
    void Awake()
    {
        skippable = tilesData.skippableTiles;
    }

    void Start()
    {
        inputActions = new InputSystem_Actions();
        inputActions.Enable();
    }

    void Update()
    {
        isActive = inputActions.Player.DashActivate.IsPressed();
        if (isActive) PlayerController.moveDistance = SPEEDY_MULTIPLIER;
        else PlayerController.moveDistance = 1;
    }

    void OnDisable()
    {
        isActive = false;
    }

    void OnDestroy()
    {
        inputActions.Disable();
    }

    public static bool CanSkip(Tile type)
    {
        return skippable.Contains(type);
    }
}
