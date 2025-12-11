using System;
using UnityEngine;
using UnityEngine.Tilemaps;

public class BossManager : MonoBehaviour
{
    [SerializeField] private BossController bossController;
    [SerializeField] private Tilemap tilemap;
    [SerializeField] private Tile toggleBossType;
    private bool bossActive = false;
    
    void Start()
    {
        PlayerController.AfterMoveEvent += AfterMove;
    }

    void Update()
    {
        
    }

    void OnDestroy()
    {
        PlayerController.AfterMoveEvent -= AfterMove;
    }

    void AfterMove(object sender, Vector3Int newPosition)
    {
        Tile type = tilemap.GetTile<Tile>(newPosition);
        if (type == toggleBossType)
        {
            bossActive = !bossActive;
            bossController.mover.SetPositionAtomic(newPosition);
            bossController.gameObject.SetActive(bossActive);
        }
    }
}
