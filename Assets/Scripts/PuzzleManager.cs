using UnityEngine;
using UnityEngine.Tilemaps;

public class PuzzleManager : MonoBehaviour
{
    [SerializeField] private ColorPair[] colorPairs;
    [System.Serializable] public class ColorPair
    {
        public Tile doorType;
        public Tile buttonType;
        public AllowedActivator allowed;
        [HideInInspector] public bool activated = false;
        [HideInInspector] public Vector3Int currentPosition;

        public enum AllowedActivator {PLAYER, BOX}
    }
    [SerializeField] private Tile resettableTile;
    [SerializeField] private Tile originalTile;
    [SerializeField] private GameObject openDoorEffect;
    [SerializeField] private GameObject resetDoorEffect;
    [SerializeField] private GameObject flowerEffect;
    [SerializeField] private GameObject collectEffect;
    [SerializeField] private AudioClip openDoorAudioClip;
    [SerializeField] private AudioClip healthAudioClip;
    [SerializeField] private AudioClip chestAudioClip;
    [SerializeField] private AudioClip pedestalAudioClip;
    [SerializeField] private AudioSource audioSource;
    [Header("Tools")]
    [SerializeField] private GameObject wandTool;
    [SerializeField] private GameObject speedbootsTool;
    [SerializeField] private GameObject lyreTool;
    private TilesScriptableObject tilesData;

    void Awake()
    {
        PlayerController.AfterMoveEvent += AfterMove;
        BoxController.AfterMoveEvent += AfterBoxMove;
        GameManager.ChangeRoomEvent += ChangeRoom;
        GameManager.PuzzleResetEvent += PuzzleReset;
        GameManager.ChangeLevelEvent += ChangeTilemap;

        wandTool.GetComponent<ITool>().Available = SaveManager.currentSaveData.firewandUnlocked;
        speedbootsTool.GetComponent<ITool>().Available = SaveManager.currentSaveData.speedbootsUnlocked;
        lyreTool.GetComponent<ITool>().Available = SaveManager.currentSaveData.lyreUnlocked;
    }

    void OnDestroy()
    {
        PlayerController.AfterMoveEvent -= AfterMove;
        BoxController.AfterMoveEvent -= AfterBoxMove;
        GameManager.ChangeRoomEvent -= ChangeRoom;
        GameManager.PuzzleResetEvent -= PuzzleReset;
        GameManager.ChangeLevelEvent -= ChangeTilemap;
    }

    void AfterMove(object sender, Vector3Int newPosition)
    {
        TryActivateTile(newPosition);
    }

    void AfterBoxMove(object sender, Vector3Int newPosition)
    {
        TryActivateBoxTile(newPosition);
    }

    void ChangeRoom(object sender, Vector3Int newRoomPosition)
    {
        PuzzleReset(sender);
    }

    void PuzzleReset(object sender)
    {
        GameManager.currentTilemap.SwapTile(resettableTile, originalTile);

        foreach (ColorPair pair in colorPairs)
        {
            if (pair.activated)
            {
                pair.activated = false;
                Instantiate(resetDoorEffect, GameManager.currentTilemap.layoutGrid.GetCellCenterWorld(pair.currentPosition) + Vector3.back * 3, Quaternion.identity);
                GameManager.currentTilemap.SetTile(pair.currentPosition, pair.doorType);
            }
        }
    }

    void ChangeTilemap(string oldLevel)
    {
        tilesData = GameManager.floorInformation.tileInformation;

        if (!SaveManager.currentSaveData.HasMaxFlowers())
        {
            GameManager.currentTilemap.CompressBounds();
            int counter = 0;
            foreach (var pos in GameManager.currentTilemap.cellBounds.allPositionsWithin)
            {
                Tile tile = GameManager.currentTilemap.GetTile<Tile>(pos);
                if (tile == tilesData.chestType) counter++;
            }
            SaveManager.currentSaveData.SetMaxFlowers(counter);
        }

        foreach (ColorPair pair in colorPairs)
        {
            pair.activated = false;
        }
    }

    void ActivateHealth(Vector3Int tilePosition)
    {
        audioSource.PlayOneShot(healthAudioClip);
        Instantiate(openDoorEffect, GameManager.currentTilemap.layoutGrid.GetCellCenterWorld(tilePosition) + Vector3.back * 3, Quaternion.identity);
        GameManager.currentTilemap.SetTile(tilePosition, tilesData.blankType);
        GameObject.FindGameObjectWithTag(GameUtils.PLAYER_TAG).GetComponent<PlayerController>().health.Damage(-2);
    }

    void ActivateChest(Vector3Int tilePosition)
    {
        audioSource.PlayOneShot(chestAudioClip);
        Vector3 effectPos = GameManager.currentTilemap.layoutGrid.GetCellCenterWorld(tilePosition) + Vector3.back * 3;
        Instantiate(flowerEffect, effectPos, Quaternion.identity);
        Instantiate(collectEffect, effectPos, Quaternion.identity);
        GameManager.currentTilemap.SetTile(tilePosition, tilesData.blankType);
        SaveManager.currentSaveData.SetOverrideTile(tilePosition, tilesData.blankType);
        SaveManager.currentSaveData.AddFlowers(1);
    }

    void ActivatePedestal(Vector3Int tilePosition, ITool tool)
    {
        audioSource.PlayOneShot(pedestalAudioClip);
        Instantiate(collectEffect, GameManager.currentTilemap.layoutGrid.GetCellCenterWorld(tilePosition) + Vector3.back * 3, Quaternion.identity);
        GameManager.currentTilemap.SetTile(tilePosition, tilesData.pedestalType);
        SaveManager.currentSaveData.SetOverrideTile(tilePosition, tilesData.pedestalType);
        tool.Available = true;
        GameManager.SaveGame();
    }

    void ActivateButton(Vector3Int tilePosition, Tile doorType, ref bool activatedFlag, ref Vector3Int doorPosition)
    {
        if (activatedFlag) return;

        Vector3Int roomOrigin = GameUtils.RoomTilePosition(GameUtils.TileRoomPosition(tilePosition));
        for (int x = 0; x < GameUtils.ROOM_WIDTH; x++)
        {
            for (int y = 0; y < GameUtils.ROOM_HEIGHT; y++)
            {
                Vector3Int pos = new(
                    roomOrigin.x + x - GameUtils.ROOM_WIDTH,
                    roomOrigin.y + y - GameUtils.ROOM_HEIGHT,
                    tilePosition.z
                );

                Tile tile = (Tile)GameManager.currentTilemap.GetTile(pos);

                if (tile == doorType)
                {
                    audioSource.PlayOneShot(openDoorAudioClip);
                    Instantiate(openDoorEffect, GameManager.currentTilemap.layoutGrid.GetCellCenterWorld(pos) + Vector3.back * 3, Quaternion.identity);
                    GameManager.currentTilemap.SetTile(pos, tilesData.blankType);
                    activatedFlag = true;
                    doorPosition = pos;
                    return;
                }
            }
        }

        Debug.LogError("Button placed in room without door!");
    }

    public void TryActivateTile(Vector3Int tilePosition)
    {
        // TODO: Why is this ever called while data is null to require this check?
        if (tilesData == null) return;

        Tile tile = GameManager.currentTilemap.GetTile<Tile>(tilePosition);

        if (tile == tilesData.chestType)
            ActivateChest(tilePosition);

        if (tile == tilesData.healthType)
            ActivateHealth(tilePosition);

        if (tile == tilesData.wandPedestalType)
            ActivatePedestal(tilePosition, wandTool.GetComponent<ITool>());
        if (tile == tilesData.bootsPedestalType)
            ActivatePedestal(tilePosition, speedbootsTool.GetComponent<ITool>());
        if (tile == tilesData.lyrePedestalType)
            ActivatePedestal(tilePosition, lyreTool.GetComponent<ITool>());

        foreach (ColorPair pair in colorPairs)
        {
            if (pair.allowed != ColorPair.AllowedActivator.PLAYER) continue;
            if (tile == pair.buttonType)
                ActivateButton(tilePosition, pair.doorType, ref pair.activated, ref pair.currentPosition);
        }
    }

    public void TryActivateBoxTile(Vector3Int tilePosition)
    {
        Tile tile = GameManager.currentTilemap.GetTile<Tile>(tilePosition);

        foreach (ColorPair pair in colorPairs)
        {
            if (pair.allowed != ColorPair.AllowedActivator.BOX) continue;
            if (tile == pair.buttonType)
                ActivateButton(tilePosition, pair.doorType, ref pair.activated, ref pair.currentPosition);
        }
    }
}
