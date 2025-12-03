using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

public class LyreController : MonoBehaviour, ITool
{
    public static bool available = true;
    public bool Available => available;
    
    [SerializeField] private Tilemap tilemap;
    private static List<int> lastPlayed = new();
    private static readonly int MAX_SEQUENCE_LENGTH = 10;
    private Vector3Int currentDirection;
    private static Dictionary<Vector3Int, int> lookupTable = new();

    void Awake()
    {
        lookupTable.Add(Vector3Int.right, 0);
        lookupTable.Add(Vector3Int.right + Vector3Int.down, 1);
        lookupTable.Add(Vector3Int.down, 2);
        lookupTable.Add(Vector3Int.left + Vector3Int.down, 3);
        lookupTable.Add(Vector3Int.left, 4);
        lookupTable.Add(Vector3Int.left + Vector3Int.up, 5);
        lookupTable.Add(Vector3Int.up, 6);
        lookupTable.Add(Vector3Int.right + Vector3Int.up, 7);
    }

    void Update()
    {
        currentDirection = Vector3Int.FloorToInt(new Vector3(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"), 0));
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            Use(currentDirection);
        }
    }

    void OnEnable()
    {
        PlayerController.moveDistance = 0;
    }

    void OnDisable()
    {
        PlayerController.moveDistance = 1;
    }

    void Use(Vector3Int direction)
    {
        if (direction == Vector3Int.zero) return;
        lastPlayed.Add(lookupTable[direction]);

        if (lastPlayed.Count > MAX_SEQUENCE_LENGTH)
        {
            lastPlayed.RemoveAt(0);
        }

        Vector3Int roomPosition = GameUtils.TileRoomPosition(tilemap.layoutGrid.WorldToCell(gameObject.transform.position));
        roomPosition.z = 0;

        foreach (GameObject noteTileSequenceObject in GameObject.FindGameObjectsWithTag(GameUtils.NOTE_TAG))
        {
            NoteTileSequence sequence = noteTileSequenceObject.GetComponent<NoteTileSequence>();
            if (roomPosition != sequence.roomPosition) continue;
            
            Debug.Log(string.Join(", ", sequence.notes));
            Debug.Log(string.Join(", ", lastPlayed.Skip(lastPlayed.Count - 4)));
        }
    }
}
