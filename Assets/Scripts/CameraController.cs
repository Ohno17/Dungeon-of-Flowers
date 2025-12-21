using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private GridMover mover;
    [SerializeField] private GridMover target;

    void Start()
    {
        GameManager.ChangeRoomEvent += ChangeRoom;
    }

    void OnDestroy()
    {
        GameManager.ChangeRoomEvent -= ChangeRoom;
    }

    void ChangeRoom(object sender, Vector3Int newRoomPosition)
    {
        Vector3Int roomPosition = GameUtils.TileRoomPosition(target.gridPosition);
        mover.SetPositionAtomic(roomPosition * new Vector3Int(GameUtils.ROOM_WIDTH, GameUtils.ROOM_HEIGHT));
    }
}
