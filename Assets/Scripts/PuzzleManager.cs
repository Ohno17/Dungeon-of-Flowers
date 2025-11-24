using UnityEngine;
using UnityEngine.Tilemaps;

public class PuzzleManager : MonoBehaviour
{
    [SerializeField] private Tilemap tilemap;

    [Header("Puzzle Element Tiles")]
    [SerializeField] private Tile blankType;
    [SerializeField] private Tile chestType;
    [SerializeField] private Tile wandPedestalType;
    [SerializeField] private Tile bootsPedestalType;
    [SerializeField] private Tile lyrePedestalType;
    [SerializeField] private Tile pedestalType;
    [SerializeField] private Tile redDoorType;
    [SerializeField] private Tile redButtonType;
    [SerializeField] private Tile blueDoorType;
    [SerializeField] private Tile blueButtonType;
    [SerializeField] private Tile greenDoorType;
    [SerializeField] private Tile greenButtonType;
    [SerializeField] private Tile boxDoorType;
    [SerializeField] private Tile boxButtonType;

    private bool redActivated = false;
    private bool blueActivated = false;
    private bool greenActivated = false;
    private bool boxActivated = false;
    private Vector3Int redCurrentPosition;
    private Vector3Int blueCurrentPosition;
    private Vector3Int greenCurrentPosition;
    private Vector3Int boxCurrentPosition;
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
            if (tile == chestType) maxFlowers++;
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
        if (redActivated)
        {
            redActivated = false;
            tilemap.SetTile(redCurrentPosition, redDoorType);
        }

        if (blueActivated)
        {
            blueActivated = false;
            tilemap.SetTile(blueCurrentPosition, blueDoorType);
        }

        if (greenActivated)
        {
            greenActivated = false;
            tilemap.SetTile(greenCurrentPosition, greenDoorType);
        }

        if (boxActivated)
        {
            boxActivated = false;
            tilemap.SetTile(boxCurrentPosition, boxDoorType);
        }
    }

    void ActivateChest(Vector3Int tilePosition)
    {
        tilemap.SetTile(tilePosition, blankType);
        GameManager.flowers += 1;
    }

    void ActivatePedestal(Vector3Int tilePosition, ref bool activatedFlag)
    {
        tilemap.SetTile(tilePosition, pedestalType);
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
                    tilemap.SetTile(pos, blankType);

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

        if (tile == chestType)
            ActivateChest(tilePosition);

        if (tile == wandPedestalType)
            ActivatePedestal(tilePosition, ref FirewandController.available);
        if (tile == bootsPedestalType)
            ActivatePedestal(tilePosition, ref SpeedbootsController.available);
        if (tile == wandPedestalType)
            ActivatePedestal(tilePosition, ref FirewandController.available);

        if (tile == redButtonType)
            ActivateButton(tilePosition, redDoorType, ref redActivated, ref redCurrentPosition);
        if (tile == blueButtonType)
            ActivateButton(tilePosition, blueDoorType, ref blueActivated, ref blueCurrentPosition);
        if (tile == greenButtonType)
            ActivateButton(tilePosition, greenDoorType, ref greenActivated, ref greenCurrentPosition);
    }

    public void TryActivateBoxTile(Vector3Int tilePosition)
    {
        Tile tile = tilemap.GetTile<Tile>(tilePosition);

        if (tile == boxButtonType)
            ActivateButton(tilePosition, boxDoorType, ref boxActivated, ref boxCurrentPosition);
    }
}
