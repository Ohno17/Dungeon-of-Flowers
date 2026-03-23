using System.Collections;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;
using UnityEngine.Tilemaps;

public class OutskirtsEnemyArenaFirst : MonoBehaviour, ITriggerable
{
    private static readonly WaitForSeconds checkDelay = new(2f);
    private static readonly WaitForSeconds spawnDelay = new(3.5f);

    [SerializeField] private GameObject enemyObject;
    [SerializeField] private GameObject doorParticles;
    [SerializeField] private GameObject unlockParticle;
    [SerializeField] private GameObject spawnParticle;
    [SerializeField] private Tilemap tilemap;
    private EnemyController enemy;
    private bool didDefeat = false;
    private bool shouldReset = false;
   
    public IEnumerator Trigger()
    {
        if (SaveManager.currentSaveData.outskirtsFirstEnemyArena) yield break;
        SaveManager.currentSaveData.outskirtsFirstEnemyArena = true;

        PlayerController.DiedEvent += OnPlayerDefeat;

        GameManager.inputActions.Player.Disable();

        Instantiate(spawnParticle, transform.position + new Vector3(-4, 0) + Vector3.back * 3, Quaternion.identity);
        yield return spawnDelay;
        enemy = Instantiate(enemyObject, transform.position + new Vector3(-4, 0), Quaternion.identity).GetComponent<EnemyController>();
        enemy.health.DiedEvent += OnEnemyDefeat;
        enemy.canMove = false;
        yield return spawnDelay;

        GameManager.inputActions.Player.Enable();
        enemy.canMove = true;

        while (!didDefeat)
        {
            yield return checkDelay;
            if (shouldReset)
            {
                shouldReset = false;
                yield break;
            }
        }

        Vector3Int upperTileLocation = tilemap.layoutGrid.WorldToCell(transform.position);
        Vector3Int lowerTileLocation = upperTileLocation + new Vector3Int(0, -1);

        tilemap.SetTile(upperTileLocation, GameManager.floorInformation.tileInformation.blankType);
        tilemap.SetTile(lowerTileLocation, GameManager.floorInformation.tileInformation.blankType);
        SaveManager.currentSaveData.SetOverrideTile(upperTileLocation, GameManager.floorInformation.tileInformation.blankType);
        SaveManager.currentSaveData.SetOverrideTile(lowerTileLocation, GameManager.floorInformation.tileInformation.blankType);

        Instantiate(doorParticles, GameManager.currentTilemap.layoutGrid.GetCellCenterWorld(upperTileLocation) + Vector3.back * 3, Quaternion.identity);
        Instantiate(doorParticles, GameManager.currentTilemap.layoutGrid.GetCellCenterWorld(lowerTileLocation) + Vector3.back * 3, Quaternion.identity);
        Instantiate(unlockParticle, GameManager.currentTilemap.layoutGrid.GetCellCenterWorld(lowerTileLocation) + Vector3.back * 3 + Vector3.up * 0.5f, Quaternion.identity);

        GameManager.inputActions.Player.Enable();
    }

    void OnPlayerDefeat()
    {
        enemy.health.DiedEvent -= OnEnemyDefeat;
        Destroy(enemy);

        shouldReset = true;

        SaveManager.currentSaveData.outskirtsFirstEnemyArena = false;
        PlayerController.DiedEvent -= OnPlayerDefeat;
    }

    void OnEnemyDefeat()
    {
        didDefeat = true;
        
        enemy.health.DiedEvent -= OnEnemyDefeat;
        PlayerController.DiedEvent -= OnPlayerDefeat;
    }

}
