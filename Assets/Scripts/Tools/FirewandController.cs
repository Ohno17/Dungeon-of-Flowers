using UnityEngine;
using UnityEngine.Tilemaps;

public class FirewandController : MonoBehaviour, ITool
{
    [SerializeField] private LineRenderer lineRenderer;
    [SerializeField] private Tilemap tilemap;
    [SerializeField] private Tile meltedType;
    [SerializeField] private Tile meltableTile;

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
        RaycastHit2D hit = Physics2D.Raycast(gameObject.transform.position, (Vector3) direction, GameUtils.ROOM_WIDTH);

        Vector3[] points = new Vector3[]
        {
            gameObject.transform.position,
            hit.point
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
