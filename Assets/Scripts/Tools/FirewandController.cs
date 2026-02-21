using UnityEngine;
using UnityEngine.Tilemaps;

public class FirewandController : MonoBehaviour, ITool
{
    public static bool available = false;
    public bool Available
    {
        get { return available; }
        set
        {
            gameObject.SetActive(value);
            available = value;
        }
    }

    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private LineRenderer lineRenderer;
    [SerializeField] private float lineRendererFadeCoefficient = 2f;
    [SerializeField] private Tile meltedType;
    [SerializeField] private Tile meltableTile;
    [SerializeField] private GameObject meltingParticleEffect;
    private InputSystem_Actions inputActions;
    private Vector3Int lastDirection = Vector3Int.zero;
    private float lastUsedTime = 0;

    void Start()
    {
        inputActions = new InputSystem_Actions();
        inputActions.Enable();

        spriteRenderer.enabled = false;
    }
    
    void Update()
    {
        if (GameManager.state == GameManager.GameState.PAUSE) return;
        
        bool currentlyActive = inputActions.Player.ActivateTool0.IsPressed();

        spriteRenderer.enabled = currentlyActive;
        lineRenderer.material.SetFloat("_Alpha", 1 - Mathf.Clamp01(lineRendererFadeCoefficient * (Time.time - lastUsedTime)));

        if (!currentlyActive)
        {
            lastDirection = Vector3Int.zero;
            return;
        }

        // below skipped if not active
        Vector3Int controlDirection = Vector3Int.FloorToInt(inputActions.Player.Directional.ReadValue<Vector2>());
        if (controlDirection.x != 0)
            controlDirection = new Vector3Int(controlDirection.x, 0, 0);
        else if (controlDirection.y != 0)
            controlDirection = new Vector3Int(0, controlDirection.y, 0);

        if (
            controlDirection != Vector3.zero &&
            controlDirection != lastDirection &&
            inputActions.Player.ActivateTool0.IsPressed()
        )
        {
            Use(controlDirection);
        }
        
        lastDirection = controlDirection;
    }

    void OnDestroy()
    {
        inputActions?.Disable();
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
