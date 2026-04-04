using System.Collections;
using UnityEngine;
using UnityEngine.Tilemaps;

public class OutskirtsEnemyArenaThird : MonoBehaviour, ITriggerable
{
    private static readonly WaitForSeconds spawnDelay = new(3.5f);

    [SerializeField] private GameObject enemyObject;
    [SerializeField] private GameObject weakEnemyObject;
    [SerializeField] private GameObject doorParticles;
    [SerializeField] private GameObject unlockParticle;
    [SerializeField] private GameObject spawnParticle;
    [SerializeField] private Tilemap tilemap;
    [SerializeField] private Tile blockType;
    [SerializeField] private Vector3IntZone previousDoor;
    [SerializeField] private Vector3IntZone nextDoor;
    private EnemyController enemyOne;
    private EnemyController enemyTwo;
    private EnemyController enemyThree;
    private int defeated = 0;

    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        previousDoor.DrawGizmoTile(tilemap);
        nextDoor.DrawGizmoTile(tilemap);
    }

    public IEnumerator Trigger()
    {
        if (SaveManager.currentSaveData.outskirtsThirdEnemyArena) yield break;
        if (enemyOne != null || enemyTwo != null || enemyThree != null) yield break;

        defeated = 0;

        PlayerController.DiedEvent += OnPlayerDefeat;
        GameObject.FindGameObjectWithTag(GameUtils.PLAYER_TAG).GetComponent<PlayerController>().mover.initalPosition.x = previousDoor.min.x - 1; // make sure player not stuck in door

        GameManager.inputActions.Player.Disable();

        Instantiate(spawnParticle, transform.position + new Vector3(-4, 0) + Vector3.back * 3, Quaternion.identity);
        Instantiate(spawnParticle, transform.position + new Vector3(1, 1) + Vector3.back * 3, Quaternion.identity);
        Instantiate(spawnParticle, transform.position + new Vector3(0, -2) + Vector3.back * 3, Quaternion.identity);
        yield return spawnDelay;
        enemyOne = Instantiate(enemyObject, transform.position + new Vector3(-4, 0), Quaternion.identity).GetComponent<EnemyController>();
        enemyTwo = Instantiate(enemyObject, transform.position + new Vector3(1, 1), Quaternion.identity).GetComponent<EnemyController>();
        enemyThree = Instantiate(weakEnemyObject, transform.position + new Vector3(0, -2), Quaternion.identity).GetComponent<EnemyController>();
        enemyOne.health.DiedEvent += OnEnemyDefeat;
        enemyTwo.health.DiedEvent += OnEnemyDefeat;
        enemyThree.health.DiedEvent += OnEnemyDefeat;
        enemyOne.canMove = false;
        enemyTwo.canMove = false;
        enemyThree.canMove = false;
        yield return spawnDelay;

        foreach (Vector3Int tilePosition in previousDoor.GetPositions())
        {
            tilemap.SetTile(tilePosition, blockType);
            Instantiate(doorParticles, GameManager.currentTilemap.layoutGrid.GetCellCenterWorld(tilePosition) + Vector3.back * 3, Quaternion.identity);
        }

        GameManager.inputActions.Player.Enable();
        enemyOne.canMove = true;
        enemyTwo.canMove = true;
        enemyThree.canMove = true;
    }

    void OnPlayerDefeat()
    {
        enemyOne.health.DiedEvent -= OnEnemyDefeat;
        enemyTwo.health.DiedEvent -= OnEnemyDefeat;
        enemyThree.health.DiedEvent -= OnEnemyDefeat;
        if (enemyOne != null) Destroy(enemyOne.gameObject);
        if (enemyTwo != null) Destroy(enemyTwo.gameObject);
        if (enemyThree != null) Destroy(enemyThree.gameObject);

        foreach (Vector3Int tilePosition in previousDoor.GetPositions())
        {
            tilemap.SetTile(tilePosition, GameManager.floorInformation.tileInformation.blankType);
            Instantiate(doorParticles, GameManager.currentTilemap.layoutGrid.GetCellCenterWorld(tilePosition) + Vector3.back * 3, Quaternion.identity);
        }

        PlayerController.DiedEvent -= OnPlayerDefeat;
    }

    void OnEnemyDefeat()
    {
        defeated += 1;
        if (defeated < 3) return;

        SaveManager.currentSaveData.outskirtsThirdEnemyArena = true;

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

        enemyOne.health.DiedEvent -= OnEnemyDefeat;
        enemyTwo.health.DiedEvent -= OnEnemyDefeat;
        enemyThree.health.DiedEvent -= OnEnemyDefeat;
        PlayerController.DiedEvent -= OnPlayerDefeat;
    }

}
