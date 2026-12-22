using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

public class LampreyIntro : MonoBehaviour, ITriggerable
{
    private static readonly WaitForSeconds shakeDelay = new(3f);

    [SerializeField] AudioClip music;
    [SerializeField] AudioClip shakeSound;
    [SerializeField] AudioSource audioSource;
    [SerializeField] GameObject lampreyObject;
    [SerializeField] private Tilemap tilemap;
    [SerializeField] private Tile blockType;
    [SerializeField] private GameObject doorParticle;
    [SerializeField] private Vector3IntZone previousDoor;
    [SerializeField] private Vector3IntZone nextDoor;
    [SerializeField] private Vector3Int respawnPoint;
    [Header("Lamprey Path")]
    [SerializeField] private List<LampreyController.TargetPoint> points;
    private LampreyController lamprey;
    private bool didIntro = false;

    void Start()
    {
        music.LoadAudioData();
    }

    void OnDestroy()
    {
        music.UnloadAudioData();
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
        Gizmos.DrawWireSphere(points[0].point, 1);
        for (int i = 1; i < points.Count; i++)
        {
            Gizmos.DrawLine(points[i - 1].point, points[i].point);
            Gizmos.DrawWireSphere(points[i].point, 1);
            Handles.Label(points[i].point, "#"+i, style);
        }
        #endif
    }

    public IEnumerator Trigger()
    {
        SaveManager.currentSaveData.lampreyBoss = false; // REMOVE THIS REMOVE THIS REMOVE THIS
        SaveManager.currentSaveData.lampreyBossArena = false;
        SaveManager.currentSaveData.lampreyBossArenaLong = false;

        if (SaveManager.currentSaveData.lampreyBoss) yield break;
        if (lamprey != null) yield break;

        PlayerController.canReset = false;
        PlayerController.DiedEvent += OnPlayerDefeat;
        GameObject.FindGameObjectWithTag(GameUtils.PLAYER_TAG).GetComponent<PlayerController>().mover.initalPosition = respawnPoint; // make sure player not stuck in door

        GameManager.inputActions.Player.Disable();
        GameManager.inputActions.UI.Enable();

        if (!didIntro)
        {
            didIntro = true;

            yield return shakeDelay;
            CameraController.Screenshake(5f);
            audioSource.PlayOneShot(shakeSound);
            yield return shakeDelay;
            MusicManager.Instance.BossAlive(music, 5.6f, 107f);
            CameraController.Screenshake(7f);
            audioSource.PlayOneShot(shakeSound);
        }
        else MusicManager.Instance.BossAlive(music, 5.6f, 107f);

        yield return shakeDelay;
        CameraController.Screenshake(9f);
        audioSource.PlayOneShot(shakeSound);
        yield return shakeDelay;

        // instantiate lamprey, add OnEnemyDefeat events to it
        lamprey = Instantiate(lampreyObject, transform.position, Quaternion.identity).GetComponent<LampreyController>();
        lamprey.SetPoints(points);
        lamprey.ReachedEndEvent += ReachedEnd;

        foreach (Vector3Int tilePosition in previousDoor.GetPositions())
        {
            tilemap.SetTile(tilePosition, blockType);
            Instantiate(doorParticle, GameManager.currentTilemap.layoutGrid.GetCellCenterWorld(tilePosition) + Vector3.back * 3, Quaternion.identity);
        }
        foreach (Vector3Int tilePosition in nextDoor.GetPositions()) // Open next door for lamprey to come out
        {
            tilemap.SetTile(tilePosition, GameManager.floorInformation.tileInformation.blankType);
            Instantiate(doorParticle, GameManager.currentTilemap.layoutGrid.GetCellCenterWorld(tilePosition) + Vector3.back * 3, Quaternion.identity);
        }

        GameManager.inputActions.Player.Enable();
        GameManager.inputActions.UI.Disable();
    }

    void ReachedEnd()
    {
        SaveManager.currentSaveData.lampreyBoss = true;

        MusicManager.Instance.BossDied();

        foreach (Vector3Int tilePosition in previousDoor.GetPositions())
        {
            tilemap.SetTile(tilePosition, GameManager.floorInformation.tileInformation.blankType);
            Instantiate(doorParticle, GameManager.currentTilemap.layoutGrid.GetCellCenterWorld(tilePosition) + Vector3.back * 3, Quaternion.identity);
        }
        foreach (Vector3Int tilePosition in nextDoor.GetPositions()) // Finally save the next door as open
        {
            SaveManager.currentSaveData.SetOverrideTile(tilePosition, GameManager.floorInformation.tileInformation.blankType);
        }

        lamprey.ReachedEndEvent -= ReachedEnd;
        PlayerController.DiedEvent -= OnPlayerDefeat;
        PlayerController.canReset = true;
    }

    void OnPlayerDefeat()
    {
        lamprey.ReachedEndEvent -= ReachedEnd;
        Destroy(lamprey.gameObject);

        MusicManager.Instance.BossPass();

        foreach (Vector3Int tilePosition in previousDoor.GetPositions())
        {
            tilemap.SetTile(tilePosition, GameManager.floorInformation.tileInformation.blankType);
            Instantiate(doorParticle, GameManager.currentTilemap.layoutGrid.GetCellCenterWorld(tilePosition) + Vector3.back * 3, Quaternion.identity);
        }
        foreach (Vector3Int tilePosition in nextDoor.GetPositions()) // Close next door for lamprey to come out next time
        {
            tilemap.SetTile(tilePosition, blockType);
            Instantiate(doorParticle, GameManager.currentTilemap.layoutGrid.GetCellCenterWorld(tilePosition) + Vector3.back * 3, Quaternion.identity);
        }

        PlayerController.DiedEvent -= OnPlayerDefeat;
        PlayerController.canReset = true;
    }
}
