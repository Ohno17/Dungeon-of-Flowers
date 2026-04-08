using UnityEngine;

public class CameraController : MonoBehaviour
{
    public static bool overrideMode = false;
    public static Vector3 overridePosition = Vector3.zero;
    public static float overrideZoom = 0;
    
    private static float screenshakeAmount = 0f;
    [SerializeField] private float screenshakeLerpSpeed = 5f;

    [SerializeField] private GridMover mover;
    [SerializeField] private GridMover target;
    private bool insideCameraZone = false;
    private bool insideZoomZone = false;
    private Vector3 positionTarget = Vector3.zero;
    private float halfHeightTarget = 0;

    void Start()
    {
        ClearOverride();
        
        GameManager.ChangeRoomEvent += ChangeRoom;
        PlayerController.AfterMoveEvent += AfterMove;
    }

    void Update()
    {
        mover.enabled = !insideZoomZone && !overrideMode;
        
        // Lerp screenshake to zero
        screenshakeAmount = Mathf.Lerp(screenshakeAmount, 0f, screenshakeLerpSpeed * Time.deltaTime);
        
        if (overrideMode)
        {
            Camera.main.orthographicSize = Mathf.Lerp(Camera.main.orthographicSize, overrideZoom, Time.deltaTime * 5);
            Vector3 shakeOffset = Vector3.right * Random.Range(-screenshakeAmount, screenshakeAmount);
            Camera.main.transform.position = Vector3.Lerp(Camera.main.transform.position, overridePosition + shakeOffset, Time.deltaTime * 5);
            return;
        }
        Camera.main.orthographicSize = Mathf.Lerp(Camera.main.orthographicSize, insideZoomZone ? halfHeightTarget : 5, Time.deltaTime * 5);
        
        Vector3 targetPos = insideZoomZone ? positionTarget : mover.transform.position;
        Vector3 shakeOffsetNormal = Vector3.right * Random.Range(-screenshakeAmount, screenshakeAmount);
        Camera.main.transform.position = Vector3.Lerp(Camera.main.transform.position - mover.worldOffset, targetPos + shakeOffsetNormal, Time.deltaTime * 5) + mover.worldOffset;
    }

    void OnDestroy()
    {
        GameManager.ChangeRoomEvent -= ChangeRoom;
        PlayerController.AfterMoveEvent -= AfterMove;
    }

    void AfterMove(object sender, Vector3Int newPosition)
    {
        foreach (var zoomZone in GameManager.floorInformation.zoomZones)
        {
            if (zoomZone.zone.IsWithinBounds(newPosition))
            {
                insideZoomZone = true;
                positionTarget = zoomZone.position;
                positionTarget.z = Camera.main.transform.position.z;
                halfHeightTarget = zoomZone.halfVerticalSize;
                return;
            }
        }
        insideZoomZone = false;
        halfHeightTarget = 5;
        positionTarget = Vector3.zero;

        Vector3Int roomPosition = GameUtils.TileRoomPosition(newPosition);
        Vector3IntZone zone = new();
        bool prevInsideZone = insideCameraZone;

        insideCameraZone = false;
        foreach (var cameraZone in GameManager.floorInformation.cameraZones)
        {
            if (cameraZone.IsWithinBounds(roomPosition))
            {
                insideCameraZone = true;
                zone = cameraZone;
            }
        }

        if (!insideCameraZone) return;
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
        if (insideCameraZone || insideZoomZone) return;
        Vector3Int roomPosition = GameUtils.TileRoomPosition(target.gridPosition);
        mover.SetPositionAtomic(roomPosition * GameUtils.ROOM_SIZE);

        Camera.main.orthographicSize = 5;
    }

    public static void SetOverride(Vector3 position, float halfHeight)
    {
        overridePosition = position;
        overrideZoom = halfHeight;
        overrideMode = true;
    }

    public static void ClearOverride()
    {
        overrideMode = false;
    }

    public static void Screenshake(float amount)
    {
        screenshakeAmount = amount * OptionsManager.currentOptionsData.screenshakeCoefficient;
    }
}
