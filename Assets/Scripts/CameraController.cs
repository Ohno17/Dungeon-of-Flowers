using UnityEngine;

public class CameraController : MonoBehaviour
{
    public static float lerpedZoom = 0;
    [SerializeField] private GridMover mover;
    [SerializeField] private GridMover target;
    private bool insideZone = false;

    void Start()
    {
        GameManager.ChangeRoomEvent += ChangeRoom;
        PlayerController.AfterMoveEvent += AfterMove;
    }

    void OnDestroy()
    {
        GameManager.ChangeRoomEvent -= ChangeRoom;
        PlayerController.AfterMoveEvent -= AfterMove;
    }

    void AfterMove(object sender, Vector3Int newPosition)
    {
        Vector3Int roomPosition = GameUtils.TileRoomPosition(newPosition);
        Vector3IntZone zone = new();
        bool prevInsideZone = insideZone;

        insideZone = false;
        foreach (var cameraZone in GameManager.floorInformation.cameraZones)
        {
            if (cameraZone.IsWithinBounds(roomPosition))
            {
                insideZone = true;
                zone = cameraZone;
            }
        }

        if (!insideZone) return;
        if (!prevInsideZone)
        {
            mover.SetPositionAtomic(roomPosition * GameUtils.ROOM_SIZE);
            return;
        }

        Vector3Int pos = target.gridPosition;
        Vector3Int minTile = GameUtils.RoomTilePosition(zone.min);
        Vector3Int maxTile = GameUtils.RoomTilePosition(zone.max);

        if (pos.x < minTile.x - (GameUtils.ROOM_WIDTH / 2)) pos.x = minTile.x - (GameUtils.ROOM_WIDTH / 2);
        if (pos.x > maxTile.x - (GameUtils.ROOM_WIDTH / 2)) pos.x = maxTile.x - (GameUtils.ROOM_WIDTH / 2);
        if (pos.y < minTile.y - (GameUtils.ROOM_HEIGHT / 2)) pos.y = minTile.y - (GameUtils.ROOM_HEIGHT / 2);
        if (pos.y > maxTile.y - (GameUtils.ROOM_HEIGHT / 2)) pos.y = maxTile.y - (GameUtils.ROOM_HEIGHT / 2);

        mover.SetPosition(pos);
    }

    void ChangeRoom(object sender, Vector3Int newRoomPosition)
    {
        if (insideZone) return;

        Vector3Int roomPosition = GameUtils.TileRoomPosition(target.gridPosition);
        mover.SetPositionAtomic(roomPosition * GameUtils.ROOM_SIZE);
    }
}
