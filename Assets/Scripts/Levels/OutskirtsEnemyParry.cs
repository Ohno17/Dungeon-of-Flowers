using System.Collections;
using UnityEngine;
using UnityEngine.Tilemaps;

public class OutskirtsEnemyParry : MonoBehaviour, ITriggerable
{
    private static readonly WaitForSeconds spawnDelay = new(3.5f);

    [SerializeField] private GameObject enemyObject;
    [SerializeField] private GameObject doorParticles;
    [SerializeField] private GameObject unlockParticle;
    [SerializeField] private GameObject spawnParticle;
    [SerializeField] private Tilemap tilemap;
    [SerializeField] private Tile blockType;
    [SerializeField] private Vector3IntZone previousDoor;
    [SerializeField] private Vector3IntZone nextDoor;
    private EnemyController enemy;
    
    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        previousDoor.DrawGizmoTile(tilemap);
        nextDoor.DrawGizmoTile(tilemap);
    }

    public IEnumerator Trigger()
    {
        if (SaveManager.currentSaveData.parryTutorial) yield break;
        if (enemy != null) yield break;

        PlayerController.canReset = false;
        PlayerController.DiedEvent += OnPlayerDefeat;
        GameObject.FindGameObjectWithTag(GameUtils.PLAYER_TAG).GetComponent<PlayerController>().mover.initalPosition.x = previousDoor.min.x - 1; // make sure player not stuck in door

        GameManager.inputActions.Player.Disable();

        DialogBubbleController.Instance.AtPosition(transform.position + Vector3.back * 3, transform.position + Vector3.right * 4 + Vector3.down * 3 + Vector3.back * 3, "Parry: play a note against the attack just as it hits. Perfect parries are the only way to break shields.");

        Instantiate(spawnParticle, transform.position + new Vector3(8, -8) + Vector3.back * 3, Quaternion.identity);
        yield return spawnDelay;
        enemy = Instantiate(enemyObject, transform.position + new Vector3(8, -8), Quaternion.identity).GetComponent<EnemyController>();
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
        DialogBubbleController.Instance.Hide();

        enemy.health.DiedEvent -= OnEnemyDefeat;
        Destroy(enemy.gameObject);

        foreach (Vector3Int tilePosition in previousDoor.GetPositions())
        {
            tilemap.SetTile(tilePosition, GameManager.floorInformation.tileInformation.blankType);
            Instantiate(doorParticles, GameManager.currentTilemap.layoutGrid.GetCellCenterWorld(tilePosition) + Vector3.back * 3, Quaternion.identity);
        }

        PlayerController.DiedEvent -= OnPlayerDefeat;
        PlayerController.canReset = true;
    }

    void OnEnemyDefeat()
    {
        DialogBubbleController.Instance.Hide();

        SaveManager.currentSaveData.parryTutorial = true;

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
        PlayerController.canReset = true;
    }

}
