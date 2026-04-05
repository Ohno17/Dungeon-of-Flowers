using UnityEngine;

static class GameUtils
{
    public const int SAVE_FILE_VERSION = 1;

    public const string FIRST_LEVEL_SCENE = "WakeUp";
    
    public const string MAIN_MENU_SCENE = "MainMenu";
    public const string TILEMAP_TAG = "MainTilemap";
    public const string MANAGERS_TAG = "GameController";
    public const string PLAYER_TAG = "Player";
    public const string PUSHABLE_TAG = "Pushable";
    public const string DIALOG_TAG = "Dialog";
    public const string NOTE_TAG = "Note";
    public static readonly Vector3Int ROOM_SIZE = new(ROOM_WIDTH, ROOM_HEIGHT, 1);
    public const int ROOM_WIDTH = 18;
    public const int ROOM_HEIGHT = 10;

    // Convert tile position to a room position
    public static Vector3Int TileRoomPosition(Vector3Int tilePosition)
    {
        int roomX = Mathf.FloorToInt((float)(tilePosition.x + (ROOM_WIDTH / 2)) / ROOM_WIDTH);
        int roomY = Mathf.FloorToInt((float)(tilePosition.y + (ROOM_HEIGHT / 2)) / ROOM_HEIGHT);
        return new(roomX, roomY);
    }

    // Convert room position to tile position of center-top-right tile
    public static Vector3Int RoomTilePosition(Vector3Int roomPosition)
    {
        int tileX = (roomPosition.x * ROOM_WIDTH) + (ROOM_WIDTH  / 2);
        int tileY = (roomPosition.y * ROOM_HEIGHT) + (ROOM_HEIGHT / 2);
        return new Vector3Int(tileX, tileY);
    }

    // https://stackoverflow.com/questions/64420140/random-enum-value-for-a-generic-enum-type-extension-method
    public static T GetRandomEnumValue<T>() where T : System.Enum
    {
        var values = System.Enum.GetValues(typeof(T));
        var index = Random.Range(0, values.Length);
        return (T) values.GetValue(index);
    }
}