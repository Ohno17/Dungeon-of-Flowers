using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

public class FirewandController : MonoBehaviour, ITool
{
    public static bool available = ToolManager.allUnlocked;
    public bool Available => available;

    [SerializeField] private LineRenderer lineRenderer;
    [SerializeField] private float lineRendererFadeCoefficient = 2f;
    [SerializeField] private Tile meltedType;
    [SerializeField] private Tile meltableTile;
    [SerializeField] private GameObject meltingParticleEffect;
    [SerializeField] private InputAction toolDirectionAction;
    [SerializeField] private InputAction toolActivateAction;
    private float lastUsedTime = 0;
    private bool held = false;

    void Start()
    {
        toolDirectionAction.Enable();
        toolActivateAction.Enable();
    }
    
    void Update()
    {
        lineRenderer.material.SetFloat("_Alpha", 1 - Mathf.Clamp01(lineRendererFadeCoefficient * (Time.time - lastUsedTime)));

        if (toolActivateAction.IsPressed())
        {
            Vector3Int controlDirection = Vector3Int.FloorToInt(toolDirectionAction.ReadValue<Vector2>());
            
            if (controlDirection.magnitude > 0.1f)
            {
                if (held) return;
                held = true;
                if (controlDirection.x != 0)
                    controlDirection = new Vector3Int(controlDirection.x, 0, 0);
                else if (controlDirection.y != 0)
                    controlDirection = new Vector3Int(0, controlDirection.y, 0);
                Use(controlDirection);
            }
            else held = false;
        }
    }

    void Use(Vector3Int direction)
    {
        RaycastHit2D hit = Physics2D.Raycast(gameObject.transform.position, (Vector3) direction);
        if (hit.collider == null) return;
        
        lastUsedTime = Time.time;

        Vector3[] points = new Vector3[]
        {
            gameObject.transform.position,
            new(hit.point.x, hit.point.y, gameObject.transform.position.z)
        };
        lineRenderer.positionCount = points.Length;
        lineRenderer.SetPositions(points);

        Vector3Int tilePosition = Vector3Int.FloorToInt((Vector3)hit.point + ((Vector3)direction / 2));
        Tile tile = (Tile)GameManager.currentTilemap.GetTile(tilePosition);
        
        if (tile == meltableTile)
        {
            Instantiate(meltingParticleEffect, GameManager.currentTilemap.layoutGrid.GetCellCenterWorld(tilePosition) + Vector3.back * 3, Quaternion.identity);
            GameManager.currentTilemap.SetTile(tilePosition, meltedType);
            SaveManager.currentSaveData.SetOverrideTile(tilePosition, meltedType);
        }

        foreach (GameObject gameObject in GameObject.FindGameObjectsWithTag(GameUtils.PUSHABLE_TAG))
        {
            BoxController box = gameObject.GetComponent<BoxController>();
            if (box == null) continue;
            
            if (box.mover.gridPosition == tilePosition)
            {
                box.SetBurning(true);
            }
        }
    }
}
