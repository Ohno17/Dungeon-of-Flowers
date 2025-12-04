using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

public class LyreController : MonoBehaviour, ITool
{
    public TilesScriptableObject tilesData;

    public static bool available = false;
    public bool Available => available;
    
    [SerializeField] private Tilemap tilemap;
    private static List<int> lastPlayed = new();
    private static readonly int MAX_SEQUENCE_LENGTH = 10;
    private Vector3Int currentDirection;
    private static readonly Dictionary<Vector3Int, int> lookupTable = new();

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

    void Start()
    {
        GameManager.ChangeRoomEvent += ChangeRoom;
        GameManager.PuzzleResetEvent += PuzzleReset;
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

    void ChangeRoom(object sender, Vector3Int newRoomPosition)
    {
        lastPlayed = new();
    }

    void PuzzleReset(object sender)
    {
        lastPlayed = new();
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

        foreach (GameObject noteTileSequenceObject in GameObject.FindGameObjectsWithTag(GameUtils.NOTE_TAG))
        {
            NoteTileSequence sequence = noteTileSequenceObject.GetComponent<NoteTileSequence>();
            if (roomPosition != sequence.roomPosition) continue;
            if (lastPlayed.Count < sequence.notes.Count) continue;

            if (sequence.notes.SequenceEqual(lastPlayed.Skip(lastPlayed.Count - sequence.notes.Count)))
                RemoveNoteTiles(roomPosition);
        }
    }

    void RemoveNoteTiles(Vector3Int roomPosition)
    {
        Vector3Int roomOrigin = GameUtils.RoomTilePosition(roomPosition);
        for (int x = 0; x < GameUtils.ROOM_WIDTH; x++)
        {
            for (int y = 0; y < GameUtils.ROOM_HEIGHT; y++)
            {
                Vector3Int pos = new(
                    roomOrigin.x + x - GameUtils.ROOM_WIDTH,
                    roomOrigin.y + y - GameUtils.ROOM_HEIGHT,
                    0
                );

                Tile tile = (Tile)tilemap.GetTile(pos);
                if (tile == tilesData.notesType) tilemap.SetTile(pos, tilesData.blankType);
            }
        }
    }
}
