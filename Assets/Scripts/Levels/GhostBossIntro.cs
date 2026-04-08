using System.Collections;
using UnityEngine;
using UnityEngine.Tilemaps;

public class GhostBossIntro : MonoBehaviour, ITriggerable
{
    private static readonly WaitForSeconds delay = new(0.3f);
    private static readonly WaitForSeconds spawnDelay = new(3.5f);

    [SerializeField] private AudioClip music;
    [SerializeField] private GameObject realBossObject;
    [SerializeField] private GameObject fakeBoss;
    [SerializeField] private GameObject vanishParticle;
    [SerializeField] private GameObject spawnParticle;
    [SerializeField] private GameObject doorParticle;
    [SerializeField] private GameObject unlockParticle;
    [SerializeField] private Tilemap tilemap;
    [SerializeField] private Tile blockType;
    [SerializeField] private Vector3IntZone previousDoor;
    [SerializeField] private Vector3IntZone nextDoor;
    private BossEnemyController realBoss;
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
        Gizmos.color = Color.yellow;
        previousDoor.DrawGizmoTile(tilemap);
        nextDoor.DrawGizmoTile(tilemap);
    }

    public IEnumerator Trigger()
    {
        if (SaveManager.currentSaveData.ghostBoss) yield break;
        if (realBoss != null) yield break;

        PlayerController.canReset = false;
        PlayerController.DiedEvent += OnPlayerDefeat;
        GameObject.FindGameObjectWithTag(GameUtils.PLAYER_TAG).GetComponent<PlayerController>().mover.initalPosition.x = previousDoor.min.x + 1; // make sure player not stuck in door

        GameManager.inputActions.Player.Disable();
        GameManager.inputActions.UI.Enable();

        if (!didIntro)
        {
            didIntro = true;

            Instantiate(spawnParticle, fakeBoss.transform.position + Vector3.back * 3, Quaternion.identity);
            yield return spawnDelay;

            Vector3 fakeBossPosition = fakeBoss.transform.position;
            fakeBossPosition.z = Camera.main.transform.position.z;
            CameraController.SetOverride(fakeBossPosition, 4);
            fakeBoss.SetActive(true);

            yield return spawnDelay;

            Vector3 speakerPosition = fakeBoss.transform.position + Vector3.back * 3;
            DialogBubbleController dialogBubbleController = DialogBubbleController.Instance;

            dialogBubbleController.AtPosition(speakerPosition, speakerPosition + Vector3.left * 3 + Vector3.down * 2, "I've realized that I regret waking you up. <sprite=0>");
            while (!GameManager.inputActions.UI.Submit.WasReleasedThisFrame() || (GameManager.state == GameManager.GameState.PAUSE)) yield return null;
            dialogBubbleController.Hide();
            yield return delay;

            dialogBubbleController.AtPosition(speakerPosition, speakerPosition + Vector3.left * 3 + Vector3.down * 2, "Forgive me for this; it's for your own sake. <sprite=0>");
            while (!GameManager.inputActions.UI.Submit.WasReleasedThisFrame() || (GameManager.state == GameManager.GameState.PAUSE)) yield return null;
            dialogBubbleController.Hide();
            yield return delay;

            fakeBoss.SetActive(false);
            Instantiate(vanishParticle, fakeBoss.transform.position + Vector3.back * 3, Quaternion.identity);
            CameraController.ClearOverride();
            yield return delay;
        }

        Instantiate(spawnParticle, transform.position + Vector3.back * 3, Quaternion.identity);
        yield return spawnDelay;
        realBoss = Instantiate(realBossObject, transform.position, Quaternion.identity).GetComponent<BossEnemyController>();
        realBoss.health.DiedEvent += OnEnemyDefeat;
        realBoss.canMove = false;
        BossHealthDisplay.AttachHealth(realBoss.health);
        MusicManager.Instance.BossAlive(music, 21.935f, 96.875f);
        yield return spawnDelay;

        foreach (Vector3Int tilePosition in previousDoor.GetPositions())
        {
            tilemap.SetTile(tilePosition, blockType);
            Instantiate(doorParticle, GameManager.currentTilemap.layoutGrid.GetCellCenterWorld(tilePosition) + Vector3.back * 3, Quaternion.identity);
        }

        GameManager.inputActions.Player.Enable();
        GameManager.inputActions.UI.Disable();
        realBoss.canMove = true;
    }

    void OnPlayerDefeat()
    {
        realBoss.health.DiedEvent -= OnEnemyDefeat;
        Destroy(realBoss.gameObject);

        BossHealthDisplay.GoAway();
        MusicManager.Instance.BossPass();

        foreach (Vector3Int tilePosition in previousDoor.GetPositions())
        {
            tilemap.SetTile(tilePosition, GameManager.floorInformation.tileInformation.blankType);
            Instantiate(doorParticle, GameManager.currentTilemap.layoutGrid.GetCellCenterWorld(tilePosition) + Vector3.back * 3, Quaternion.identity);
        }

        PlayerController.DiedEvent -= OnPlayerDefeat;
        PlayerController.canReset = true;
    }

    void OnEnemyDefeat()
    {
        SaveManager.currentSaveData.ghostBoss = true;

        MusicManager.Instance.BossDied();

        foreach (Vector3Int tilePosition in previousDoor.GetPositions())
        {
            tilemap.SetTile(tilePosition, GameManager.floorInformation.tileInformation.blankType);
            Instantiate(doorParticle, GameManager.currentTilemap.layoutGrid.GetCellCenterWorld(tilePosition) + Vector3.back * 3, Quaternion.identity);
        }
        foreach (Vector3Int tilePosition in nextDoor.GetPositions())
        {
            tilemap.SetTile(tilePosition, GameManager.floorInformation.tileInformation.blankType);
            SaveManager.currentSaveData.SetOverrideTile(tilePosition, GameManager.floorInformation.tileInformation.blankType);
            Instantiate(doorParticle, GameManager.currentTilemap.layoutGrid.GetCellCenterWorld(tilePosition) + Vector3.back * 3, Quaternion.identity);
        }
        Instantiate(unlockParticle, nextDoor.GetWorldCenterPoint(tilemap) + Vector3.back * 3, Quaternion.identity);

        realBoss.health.DiedEvent -= OnEnemyDefeat;
        PlayerController.DiedEvent -= OnPlayerDefeat;
        PlayerController.canReset = true;

        StartCoroutine(AfterScene());
    }

    IEnumerator AfterScene()
    {
        GameManager.inputActions.Player.Disable();
        GameManager.inputActions.UI.Enable();

        Instantiate(spawnParticle, fakeBoss.transform.position + Vector3.back * 3, Quaternion.identity);
        yield return spawnDelay;

        Vector3 fakeBossPosition = fakeBoss.transform.position;
        fakeBossPosition.z = Camera.main.transform.position.z;
        CameraController.SetOverride(fakeBossPosition, 4);
        fakeBoss.SetActive(true);

        yield return spawnDelay;

        Vector3 speakerPosition = fakeBoss.transform.position + Vector3.back * 3;
        DialogBubbleController dialogBubbleController = DialogBubbleController.Instance;

        dialogBubbleController.AtPosition(speakerPosition, speakerPosition + Vector3.left * 3 + Vector3.up * 2, "When I come back again, it will be the last time. <sprite=0>");
        while (!GameManager.inputActions.UI.Submit.WasReleasedThisFrame() || (GameManager.state == GameManager.GameState.PAUSE)) yield return null;
        dialogBubbleController.Hide();
        yield return delay;

        fakeBoss.SetActive(false);
        Instantiate(vanishParticle, fakeBoss.transform.position + Vector3.back * 3, Quaternion.identity);
        CameraController.ClearOverride();

        GameManager.inputActions.Player.Enable();
        GameManager.inputActions.UI.Disable();
    }

}
