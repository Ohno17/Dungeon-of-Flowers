using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;

public class DialogPosition : MonoBehaviour
{
    [TextArea] public string text;
    public Vector3 offset;
    public Grid grid;
    [HideInInspector] public Vector3Int gridPosition;
    [HideInInspector] public bool alreadyRead = false;

    [SerializeField] private bool disableAfterRead = false;

    void Start()
    {
        if (grid == null) grid = GameObject.FindGameObjectWithTag(GameUtils.TILEMAP_TAG).GetComponent<Tilemap>().layoutGrid;
        gridPosition = grid.WorldToCell(transform.position);
    }

    public string Read()
    {
        if (disableAfterRead && alreadyRead) return null;
        alreadyRead = true;
        return text.Replace("[flowers]", PuzzleManager.flowers.ToString() + "/" + PuzzleManager.maxFlowers.ToString());
    }
}
