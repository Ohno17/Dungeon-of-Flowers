using UnityEngine;
using UnityEngine.Tilemaps;

public class CameraController : MonoBehaviour
{
    [SerializeField] private GridMover mover;

    void Awake()
    {
        GameManager.ChangeRoomEvent += ChangeRoom;
        GameManager.ChangeTilemapEvent += StartSetup;
    }

    void OnDestroy()
    {
        GameManager.ChangeRoomEvent -= ChangeRoom;
    }

    void ChangeRoom(object sender, Vector3Int newRoomPosition)
    {
        mover.SetPositionAtomic(newRoomPosition * new Vector3Int(GameUtils.ROOM_WIDTH, GameUtils.ROOM_HEIGHT));
    }

    void StartSetup(Tilemap tilemap, int direction)
    {
        mover.SetPositionAtomic(Vector3Int.zero);
        GameManager.ChangeTilemapEvent -= StartSetup;
    }
}
