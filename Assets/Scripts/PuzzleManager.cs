using UnityEngine;
using UnityEngine.Tilemaps;

public class PuzzleManager : MonoBehaviour
{
    public TilesScriptableObject tilesData;

    [SerializeField] private Tilemap tilemap;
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
    
    private int maxFlowers;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PlayerController.AfterMoveEvent += AfterMove;
        BoxController.AfterMoveEvent += AfterBoxMove;
        GameManager.ChangeRoomEvent += ChangeRoom;
        GameManager.PuzzleResetEvent += PuzzleReset;

        tilemap.CompressBounds();
        foreach (var pos in tilemap.cellBounds.allPositionsWithin)
        {
            Tile tile = tilemap.GetTile<Tile>(pos);
            if (tile == tilesData.chestType) maxFlowers++;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnGUI()
    {
        GUIStyle myStyle = new(GUI.skin.label)
        {
            fontSize = 100
        };

        GUI.Label(new Rect(10, 10, 1000, 400), "Flowers: " + GameManager.flowers + "/" + maxFlowers, myStyle);
    }

    void OnDestroy()
    {
        PlayerController.AfterMoveEvent -= AfterMove;
        BoxController.AfterMoveEvent -= AfterBoxMove;
        GameManager.ChangeRoomEvent -= ChangeRoom;
        GameManager.PuzzleResetEvent -= PuzzleReset;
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
        foreach (ColorPair pair in colorPairs)
        {
            if (pair.activated)
            {
                pair.activated = false;
                tilemap.SetTile(pair.currentPosition, pair.doorType);
            }
        }
    }

    void ActivateChest(Vector3Int tilePosition)
    {
        tilemap.SetTile(tilePosition, tilesData.blankType);
        GameManager.flowers += 1;
    }

    void ActivatePedestal(Vector3Int tilePosition, ref bool activatedFlag)
    {
        tilemap.SetTile(tilePosition, tilesData.pedestalType);
        activatedFlag = true;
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

                Tile tile = (Tile)tilemap.GetTile(pos);

                if (tile == doorType)
                {
                    tilemap.SetTile(pos, tilesData.blankType);

                    activatedFlag = true;
                    doorPosition = pos;
                    return;
                }
            }
        }

        Debug.LogError("Button placed in room without door");
    }

    public void TryActivateTile(Vector3Int tilePosition)
    {
        Tile tile = tilemap.GetTile<Tile>(tilePosition);

        if (tile == tilesData.chestType)
            ActivateChest(tilePosition);

        if (tile == tilesData.wandPedestalType)
            ActivatePedestal(tilePosition, ref FirewandController.available);
        if (tile == tilesData.bootsPedestalType)
            ActivatePedestal(tilePosition, ref SpeedbootsController.available);
        if (tile == tilesData.lyrePedestalType)
            ActivatePedestal(tilePosition, ref LyreController.available);

        foreach (ColorPair pair in colorPairs)
        {
            if (pair.allowed != ColorPair.AllowedActivator.PLAYER) continue;
            if (tile == pair.buttonType)
                ActivateButton(tilePosition, pair.doorType, ref pair.activated, ref pair.currentPosition);
        }
    }

    public void TryActivateBoxTile(Vector3Int tilePosition)
    {
        Tile tile = tilemap.GetTile<Tile>(tilePosition);

        foreach (ColorPair pair in colorPairs)
        {
            if (pair.allowed != ColorPair.AllowedActivator.BOX) continue;
            if (tile == pair.buttonType)
                ActivateButton(tilePosition, pair.doorType, ref pair.activated, ref pair.currentPosition);
        }
    }
}
