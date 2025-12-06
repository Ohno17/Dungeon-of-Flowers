using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class NoteTileSequence : MonoBehaviour
{
    public Grid grid;
    public List<int> notes;
    [HideInInspector] public Vector3Int roomPosition;
    [HideInInspector] public bool done;

    void Start()
    {
        if (grid == null) grid = GameObject.FindGameObjectWithTag(GameUtils.TILEMAP_TAG).GetComponent<Tilemap>().layoutGrid;
        roomPosition = GameUtils.TileRoomPosition(grid.WorldToCell(transform.position));
    }
}
