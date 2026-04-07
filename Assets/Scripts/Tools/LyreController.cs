using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

public class LyreController : MonoBehaviour, ITool
{
    public TilesScriptableObject tilesData;
    public VoiceScriptableObject voiceData;

    
    public float lastUsedTime = -1;
    public Vector3Int lastUsedDirection = Vector3Int.zero;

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
    
    private static readonly int MAX_SEQUENCE_LENGTH = 10;
    [SerializeField] private float noteHoldSeconds = 0.1f;
    [SerializeField] private List<int> blastSpell;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private AudioSource source;
    [SerializeField] private DirectionalNotesDisplay directional;
    [SerializeField] private AudioClip blastAudioClip;
    [SerializeField] private AudioClip parryAudioClip;
    [SerializeField] private AudioClip perfectParryAudioClip;
    private static readonly Dictionary<Vector3Int, int> lookupTable = new()
    {
        { Vector3Int.right, 0 },
        { Vector3Int.right + Vector3Int.down, 1 },
        { Vector3Int.down, 2 },
        { Vector3Int.left + Vector3Int.down, 3 },
        { Vector3Int.left, 4 },
        { Vector3Int.left + Vector3Int.up, 5 },
        { Vector3Int.up, 6 },
        { Vector3Int.right + Vector3Int.up, 7 }
    };
    [SerializeField] private GameObject blastEffect;
    [SerializeField] private GameObject openDoorEffect;
    private List<int> lastPlayed = new();
    private Vector3Int currentDirection;
    private float lastChangedNote = 0;
    private bool didPlayNoteSinceChange = false;

    void Start()
    {
        GameManager.ChangeRoomEvent += ChangeRoom;
        GameManager.PuzzleResetEvent += PuzzleReset;

        spriteRenderer.enabled = false;

        lastUsedTime = -1;
        lastUsedDirection = Vector3Int.zero;
    }

    void Update()
    {
        if (GameManager.state == GameManager.GameState.PAUSE) return;

        bool currentlyActive = GameManager.inputActions.Player.ActivateTool1.IsPressed();
        spriteRenderer.enabled = currentlyActive;

        if (!currentlyActive)
        {
            directional.SetDirection(Vector3.zero);
            return;
        }
        
        // below skipped if not active
        Vector2 controlDirection = GameManager.inputActions.Player.Directional.ReadValue<Vector2>();
        if (Mathf.Abs(controlDirection.x) < 0.5f) controlDirection.x = 0;
        if (Mathf.Abs(controlDirection.y) < 0.5f) controlDirection.y = 0;
        Vector3Int newDirection = new(Sign(controlDirection.x), Sign(controlDirection.y), 0);

        if (newDirection != currentDirection)
        {
            didPlayNoteSinceChange = false;
            lastChangedNote = Time.time;
        }
        currentDirection = newDirection;
        
        if (currentDirection != Vector3Int.zero)
        {
            directional.SetDirection(currentDirection, Math.Max(float.Epsilon, Math.Min((Time.time - lastChangedNote) / (noteHoldSeconds), 1)));

            if (Time.time  - lastChangedNote > noteHoldSeconds && !didPlayNoteSinceChange)
            {
                Use(currentDirection);
                didPlayNoteSinceChange = true;
            }
        }

        MusicManager.ShouldNotPlay();
    }

    void ChangeRoom(object sender, Vector3Int newRoomPosition)
    {
        lastPlayed = new();
    }

    void PuzzleReset(object sender)
    {
        lastPlayed = new();
    }

    static int Sign(float number) {
        return number < 0 ? -1 : (number > 0 ? 1 : 0);
    }

    void Use(Vector3Int direction)
    {
        if (direction == Vector3Int.zero) return;

        lastUsedTime = Time.time;
        lastUsedDirection = direction;

        lastPlayed.Add(lookupTable[direction]);
        source.PlayOneShot(voiceData.voiceClips[lookupTable[direction]]);
        directional.StartWiggle(lookupTable[direction]);

        if (lastPlayed.Count > MAX_SEQUENCE_LENGTH)
        {
            lastPlayed.RemoveAt(0);
        }

        Vector3Int roomPosition = GameUtils.TileRoomPosition(GameManager.currentTilemap.layoutGrid.WorldToCell(gameObject.transform.position));

        if (SaveManager.currentSaveData.blastSpellUnlocked)
        {
            if (blastSpell.SequenceEqual(lastPlayed.Skip(lastPlayed.Count - blastSpell.Count)))
            {
                UseBlast();
            }
        }

        foreach (GameObject noteTileSequenceObject in GameObject.FindGameObjectsWithTag(GameUtils.NOTE_TAG))
        {
            NoteTileSequence sequence = noteTileSequenceObject.GetComponent<NoteTileSequence>();
            if (roomPosition != sequence.roomPosition) continue;
            if (lastPlayed.Count < sequence.notes.Count) continue;

            if (sequence.notes.SequenceEqual(lastPlayed.Skip(lastPlayed.Count - sequence.notes.Count)))
            {
                sequence.done = true;
                RemoveNoteTiles(roomPosition);
            }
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
                Tile tile = (Tile)GameManager.currentTilemap.GetTile(pos);
                if (tile == tilesData.notesType)
                {
                    GameManager.currentTilemap.SetTile(pos, tilesData.blankType);
                    SaveManager.currentSaveData.SetOverrideTile(pos, tilesData.blankType);
                    Instantiate(openDoorEffect, GameManager.currentTilemap.layoutGrid.GetCellCenterWorld(pos) + Vector3.back * 3, Quaternion.identity);
                }
            }
        }
    }

    void UseBlast()
    {
        Instantiate(blastEffect, transform.position + Vector3.back * 3, Quaternion.identity);
        source.PlayOneShot(blastAudioClip);

        Collider2D[] collisions = Physics2D.OverlapCircleAll(transform.position, 2.5f, ~0);
        foreach (Collider2D collision in collisions)
        {
            if (!collision.gameObject.TryGetComponent<EnemyController>(out var enemy)) continue;
            enemy.Hit(true);
        }
    }

    public void Parry(bool perfect, Vector3Int direction)
    {
        source.Stop();
        source.PlayOneShot(perfect ? perfectParryAudioClip : parryAudioClip);
        directional.Reset();
    }
}
