using UnityEngine;
using UnityEngine.Tilemaps;

public class BossManager : MonoBehaviour
{
    public static bool bossActive = false;
    [SerializeField] private BossController bossController;
    [SerializeField] private Tile toggleBossType;
    
    void Awake()
    {
        PlayerController.AfterMoveEvent += AfterMove;
    }

    void OnDestroy()
    {
        PlayerController.AfterMoveEvent -= AfterMove;
    }

    void AfterMove(object sender, Vector3Int newPosition)
    {
        Tile type = GameManager.currentTilemap.GetTile<Tile>(newPosition);
        if (type == toggleBossType)
        {
            bossActive = !bossActive;
            BossController.activatedPosition = newPosition;
            bossController.gameObject.SetActive(bossActive);
            bossController.mover.SetPositionAtomic(newPosition - new Vector3Int(1 + (GameUtils.ROOM_WIDTH / 2), 0, 0));
        }
    }
}
