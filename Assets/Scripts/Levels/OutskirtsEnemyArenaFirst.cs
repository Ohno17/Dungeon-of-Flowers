using System.Collections;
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
    [SerializeField] private Tile blockType;
    [SerializeField] private TileZone previousDoor;
    [SerializeField] private TileZone nextDoor;
    private EnemyController enemy;

    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        previousDoor.DrawGizmo(tilemap);
        nextDoor.DrawGizmo(tilemap);
    }

    public IEnumerator Trigger()
    {
        if (SaveManager.currentSaveData.outskirtsFirstEnemyArena) yield break;
        SaveManager.currentSaveData.outskirtsFirstEnemyArena = true;

        PlayerController.DiedEvent += OnPlayerDefeat;
        GameObject.FindGameObjectWithTag(GameUtils.PLAYER_TAG).GetComponent<PlayerController>().mover.initalPosition.x = previousDoor.min.x + 1; // make sure player not stuck in door

        GameManager.inputActions.Player.Disable();

        Instantiate(spawnParticle, transform.position + new Vector3(-4, 0) + Vector3.back * 3, Quaternion.identity);
        yield return spawnDelay;
        enemy = Instantiate(enemyObject, transform.position + new Vector3(-4, 0), Quaternion.identity).GetComponent<EnemyController>();
        enemy.health.DiedEvent += OnEnemyDefeat;
        enemy.canMove = false;
        yield return spawnDelay;

        foreach (Vector3Int tilePosition in previousDoor.GetPositions())
        {
            tilemap.SetTile(tilePosition, blockType);
            Instantiate(doorParticles, GameManager.currentTilemap.layoutGrid.GetCellCenterWorld(tilePosition) + Vector3.back * 3, Quaternion.identity);
        }

        GameManager.inputActions.Player.Enable();
        enemy.canMove = true;
    }

    void OnPlayerDefeat()
    {
        enemy.health.DiedEvent -= OnEnemyDefeat;
        Destroy(enemy.gameObject);

        foreach (Vector3Int tilePosition in previousDoor.GetPositions())
        {
            tilemap.SetTile(tilePosition, GameManager.floorInformation.tileInformation.blankType);
            Instantiate(doorParticles, GameManager.currentTilemap.layoutGrid.GetCellCenterWorld(tilePosition) + Vector3.back * 3, Quaternion.identity);
        }

        SaveManager.currentSaveData.outskirtsFirstEnemyArena = false;
        PlayerController.DiedEvent -= OnPlayerDefeat;
    }

    void OnEnemyDefeat()
    {
        foreach (Vector3Int tilePosition in previousDoor.GetPositions())
        {
            tilemap.SetTile(tilePosition, GameManager.floorInformation.tileInformation.blankType);
            Instantiate(doorParticles, GameManager.currentTilemap.layoutGrid.GetCellCenterWorld(tilePosition) + Vector3.back * 3, Quaternion.identity);
        }
        foreach (Vector3Int tilePosition in nextDoor.GetPositions())
        {
            tilemap.SetTile(tilePosition, GameManager.floorInformation.tileInformation.blankType);
            SaveManager.currentSaveData.SetOverrideTile(tilePosition, GameManager.floorInformation.tileInformation.blankType);
            Instantiate(doorParticles, GameManager.currentTilemap.layoutGrid.GetCellCenterWorld(tilePosition) + Vector3.back * 3, Quaternion.identity);
        }
        Instantiate(unlockParticle, nextDoor.GetWorldCenterPoint(tilemap) + Vector3.back * 3, Quaternion.identity);

        enemy.health.DiedEvent -= OnEnemyDefeat;
        PlayerController.DiedEvent -= OnPlayerDefeat;
    }

}
