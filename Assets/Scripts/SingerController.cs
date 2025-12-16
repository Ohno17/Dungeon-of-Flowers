using System.Collections.Generic;
using UnityEngine;

public class SingerController : PushableController
{
    [Header("Singer Fields")]
    public VoiceScriptableObject voiceData;

    [SerializeField] private DirectionalNotesDisplay directional;
    [SerializeField] private float secondsPerNote = 1f;
    [SerializeField] private AudioSource source;
    [SerializeField] private List<int> noteSequence;
    private static readonly Dictionary<int, Vector3Int> lookupTable = new()
    {
        { 0, Vector3Int.right},
        { 1, Vector3Int.right + Vector3Int.down },
        { 2, Vector3Int.down },
        { 3, Vector3Int.left + Vector3Int.down },
        { 4, Vector3Int.left },
        { 5, Vector3Int.left + Vector3Int.up },
        { 6, Vector3Int.up },
        { 7, Vector3Int.right + Vector3Int.up }
    };
    private int currentNoteIndex = 0;
    private float noteTimer = 0;

    override protected void Awake()
    {
        base.Awake();
        GameManager.ChangeRoomEvent += ChangeRoom;
    }

    void Start()
    {
        gameObject.SetActive(GameUtils.TileRoomPosition(mover.gridPosition) == Vector3Int.zero);
    }

    void Update()
    {
        if (currentNoteIndex >= 0) directional.SetDirection(lookupTable[noteSequence[currentNoteIndex]]);
        noteTimer += Time.deltaTime;

        if (noteTimer >= secondsPerNote)
        {
            noteTimer = 0;
            currentNoteIndex++;
            if (currentNoteIndex >= noteSequence.Count)
            {
                currentNoteIndex = 0;
            }
            directional.StartWiggle(noteSequence[currentNoteIndex]);
            source.PlayOneShot(voiceData.voiceA[noteSequence[currentNoteIndex]]);
        }

        MusicManager.ShouldNotPlay();
    }

    override protected void OnDestroy()
    {
        base.OnDestroy();
        GameManager.ChangeRoomEvent -= ChangeRoom;
    }

    void ChangeRoom(object sender, Vector3Int newRoomPosition)
    {
        bool enable = GameUtils.TileRoomPosition(mover.gridPosition) == newRoomPosition;
        if (enable) ResetSinging();
        gameObject.SetActive(enable);
    }

    override public bool TryMove(Vector3Int direction)
    {
        ResetSinging();
        return base.TryMove(direction);
    }

    void ResetSinging()
    {
        currentNoteIndex = -1;
        noteTimer = 0;
        directional.SetDirection(Vector3.zero);
    }
}
