using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.Tilemaps;

public class BoxManager : MonoBehaviour
{
    [SerializeField] private int defaultPoolSize = 6;
    [SerializeField] private int maxPoolSize = 15;
    [SerializeField] private GameObject boxPrefab;
    [SerializeField] private Tile boxType;
    private static ObjectPool<GameObject> boxPool;
    private TilesScriptableObject tilesData;

    void Start()
    {
        GameManager.ChangeRoomEvent += ChangeRoom;
        GameManager.ChangeLevelEvent += ChangeLevel;

        boxPool = new ObjectPool<GameObject>(
            CreatePooledBox,
            OnGetBox,
            OnReleaseBox,
            OnDestroyBox,
            true,
            defaultPoolSize,
            maxPoolSize
        );
    }

    void OnDestroy()
    {
        GameManager.ChangeRoomEvent -= ChangeRoom;
    }

    GameObject CreatePooledBox()
    {
        return Instantiate(boxPrefab);
    }

    void OnGetBox(GameObject box)
    {
        box.SetActive(true);
    }

    void OnReleaseBox(GameObject box)
    {
        BoxController boxController = box.GetComponent<BoxController>();
        boxController.SetBurning(false);
        box.SetActive(false);
    }

    void OnDestroyBox(GameObject box)
    {
        Destroy(box);
    }

    void ChangeRoom(object sender, Vector3Int newPosition)
    {
        Vector3Int roomOrigin = GameUtils.RoomTilePosition(newPosition);
        for (int x = 0; x < GameUtils.ROOM_WIDTH; x++)
        {
            for (int y = 0; y < GameUtils.ROOM_HEIGHT; y++)
            {
                Vector3Int pos = new(
                    roomOrigin.x + x - GameUtils.ROOM_WIDTH,
                    roomOrigin.y + y - GameUtils.ROOM_HEIGHT,
                    0
                );
                
                Tile tile = GameManager.currentTilemap.GetTile<Tile>(pos);
                if (tile == boxType)
                {
                    BoxController box = boxPool.Get().GetComponent<BoxController>();
                    box.mover.initalPosition = pos;
                    box.mover.SetPositionAtomic(pos);
                }
            }
        }
    }

    void ChangeLevel(string oldLevel)
    {
        tilesData = GameManager.floorInformation.tileInformation;
    }

    public static void ReleaseBox(GameObject box)
    {
        boxPool.Release(box);
    }
}
