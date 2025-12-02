using UnityEngine;
using UnityEngine.Tilemaps;

public class DialogPosition : MonoBehaviour
{
    [TextAreaAttribute] public string text;
    public Vector3 offset;
    public Grid grid;
    [HideInInspector] public Vector3Int gridPosition;

    void Start()
    {
        if (grid == null) grid = GameObject.FindGameObjectWithTag(GameUtils.TILEMAP_TAG).GetComponent<Tilemap>().layoutGrid;
        gridPosition = grid.WorldToCell(transform.position);
    }
}
