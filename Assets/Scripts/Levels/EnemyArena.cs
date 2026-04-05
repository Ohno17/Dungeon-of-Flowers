using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

public class EnemyArena : MonoBehaviour, ITriggerable
{
    private static readonly WaitForSeconds spawnDelay = new(3.5f);

    [SerializeField] private string saveFieldName;
    [SerializeField] private List<EnemyPlacement> enemyPlacements = new();
    [System.Serializable] private class EnemyPlacement
    {
        public GameObject enemyObject;
        public Vector3Int position;
    }
    [SerializeField] private GameObject doorParticles;
    [SerializeField] private GameObject unlockParticle;
    [SerializeField] private GameObject spawnParticle;
    [SerializeField] private Tilemap tilemap;
    [SerializeField] private Tile blockType;
    [SerializeField] private Vector3Int respawnPoint;
    [SerializeField] private Vector3IntZone previousDoor;
    [SerializeField] private Vector3IntZone nextDoor;
    private readonly List<EnemyController> enemies = new();
    private FieldInfo saveField;
    private int defeated = 0;

    void Start()
    {
        saveField = typeof(SaveManager.FileData).GetField(saveFieldName, BindingFlags.Instance | BindingFlags.Public);
    }

    void OnDrawGizmos()
    {
        #if UNITY_EDITOR
        GUIStyle style = new(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter
        };

        Gizmos.color = Color.yellow;
        previousDoor.DrawGizmoTile(tilemap);
        nextDoor.DrawGizmoTile(tilemap);

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(tilemap.layoutGrid.GetCellCenterWorld(respawnPoint), 1);

        Gizmos.color = Color.red;
        foreach (EnemyPlacement enemyPlacement in enemyPlacements)
        {
            Vector3 pos = tilemap.layoutGrid.GetCellCenterWorld(enemyPlacement.position);
            Gizmos.DrawWireSphere(pos, 0.5f);
            Handles.Label(pos, enemyPlacement.enemyObject.name, style);
        }
        #endif
    }

    public IEnumerator Trigger()
    {
        if ((bool)saveField.GetValue(SaveManager.currentSaveData)) yield break;
        foreach (EnemyController enemy in enemies)
        {
            if (enemy != null) yield break; // If any still alive
        }

        defeated = 0;

        PlayerController.DiedEvent += OnPlayerDefeat;
        GameObject.FindGameObjectWithTag(GameUtils.PLAYER_TAG).GetComponent<PlayerController>().mover.initalPosition = respawnPoint; // make sure player not stuck in door

        GameManager.inputActions.Player.Disable();

        foreach (EnemyPlacement enemyPlacement in enemyPlacements)
        {
            Instantiate(spawnParticle, tilemap.layoutGrid.GetCellCenterWorld(enemyPlacement.position) + Vector3.back * 3, Quaternion.identity);
        }
        yield return spawnDelay;
        foreach (EnemyPlacement enemyPlacement in enemyPlacements)
        {
            EnemyController enemy = Instantiate(enemyPlacement.enemyObject, tilemap.layoutGrid.GetCellCenterWorld(enemyPlacement.position), Quaternion.identity).GetComponent<EnemyController>();
            enemy.health.DiedEvent += OnEnemyDefeat;
            enemy.canMove = false;
            enemies.Add(enemy);
        }
        yield return spawnDelay;

        foreach (Vector3Int tilePosition in previousDoor.GetPositions())
        {
            tilemap.SetTile(tilePosition, blockType);
            Instantiate(doorParticles, tilemap.layoutGrid.GetCellCenterWorld(tilePosition) + Vector3.back * 3, Quaternion.identity);
        }

        GameManager.inputActions.Player.Enable();
        foreach (EnemyController enemy in enemies)
        {
            enemy.canMove = true;
        }
    }

    void OnPlayerDefeat()
    {
        foreach (EnemyController enemy in enemies)
        {
            enemy.health.DiedEvent -= OnEnemyDefeat;
            if (enemy != null) Destroy(enemy.gameObject);
        }

        foreach (Vector3Int tilePosition in previousDoor.GetPositions())
        {
            tilemap.SetTile(tilePosition, GameManager.floorInformation.tileInformation.blankType);
            Instantiate(doorParticles, tilemap.layoutGrid.GetCellCenterWorld(tilePosition) + Vector3.back * 3, Quaternion.identity);
        }

        PlayerController.DiedEvent -= OnPlayerDefeat;
    }

    void OnEnemyDefeat()
    {
        defeated += 1;
        if (defeated < enemyPlacements.Count) return;

        saveField.SetValue(SaveManager.currentSaveData, true);

        foreach (Vector3Int tilePosition in previousDoor.GetPositions())
        {
            tilemap.SetTile(tilePosition, GameManager.floorInformation.tileInformation.blankType);
            Instantiate(doorParticles, tilemap.layoutGrid.GetCellCenterWorld(tilePosition) + Vector3.back * 3, Quaternion.identity);
        }
        foreach (Vector3Int tilePosition in nextDoor.GetPositions())
        {
            tilemap.SetTile(tilePosition, GameManager.floorInformation.tileInformation.blankType);
            SaveManager.currentSaveData.SetOverrideTile(tilePosition, GameManager.floorInformation.tileInformation.blankType);
            Instantiate(doorParticles, tilemap.layoutGrid.GetCellCenterWorld(tilePosition) + Vector3.back * 3, Quaternion.identity);
        }
        Instantiate(unlockParticle, nextDoor.GetWorldCenterPoint(tilemap) + Vector3.back * 3, Quaternion.identity);

        foreach (EnemyController enemy in enemies)
        {
            enemy.health.DiedEvent -= OnEnemyDefeat;
        }
        PlayerController.DiedEvent -= OnPlayerDefeat;
    }

}
