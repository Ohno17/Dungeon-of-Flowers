using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Tilemaps;

public class FirewandController : MonoBehaviour, ITool
{
    public static bool available = false;
    public bool Available => available;

    [SerializeField] private LineRenderer lineRenderer;
    [SerializeField] private float lineRendererFadeCoefficient = 2f;
    [SerializeField] private Tilemap tilemap;
    [SerializeField] private Tile meltedType;
    [SerializeField] private Tile meltableTile;
    private float lastUsedTime = 0;

    void Update()
    {
        lineRenderer.material.SetFloat("_Alpha", 1 - Mathf.Clamp01(lineRendererFadeCoefficient * (Time.time - lastUsedTime)));

        if (Input.GetKey(KeyCode.LeftShift))
        {
            if (Input.GetKeyDown(KeyCode.A)) Use(Vector3Int.left);
            if (Input.GetKeyDown(KeyCode.D)) Use(Vector3Int.right);
            if (Input.GetKeyDown(KeyCode.W)) Use(Vector3Int.up);
            if (Input.GetKeyDown(KeyCode.S)) Use(Vector3Int.down);
        }
    }

    public void OnEnable()
    {
        Debug.Log("firewand enabled");
    }

    public void OnDisable()
    {
        Debug.Log("firewand disabled");
    }

    public void Use(Vector3Int direction)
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
        Tile tile = (Tile)tilemap.GetTile(tilePosition);
        
        if (tile == meltableTile)
            tilemap.SetTile(tilePosition, meltedType);

        foreach (GameObject gameObject in GameObject.FindGameObjectsWithTag(GameUtils.BOX_TAG))
        {
            BoxController box = gameObject.GetComponent<BoxController>();
            if (box.mover.gridPosition == tilePosition)
            {
                box.StartBurning();
            }
        }
    }
}
