using UnityEngine;
using UnityEngine.Tilemaps;

public class FirewandController : MonoBehaviour, ITool
{
    public static bool available = false;
    public bool Available
    {
        get { return available; }
        set
        {
            gameObject.SetActive(value);
            available = value;
        }
    }

    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private LineRenderer lineRenderer;
    [SerializeField] private ParticleSystem chargeParticle;
    [SerializeField] private ParticleSystem completeChargeParticle;
    [SerializeField] private float lineRendererFadeCoefficient = 2f;
    [SerializeField] private float chargeTimeNeeded = 0.5f;
    [SerializeField] private Tile meltedType;
    [SerializeField] private Tile meltableType;
    [SerializeField] private Tile upgradedMeltedType;
    [SerializeField] private Tile upgradedMeltableType;
    [SerializeField] private GameObject meltingParticleEffect;
    [SerializeField] private GameObject upgradedMeltingParticleEffect;
    [SerializeField] private GameObject hitParticleEffect;
    [SerializeField] private AudioClip shootAudioClip;
    [SerializeField] private AudioClip finishedChargeAudioClip;
    [SerializeField] private AudioSource audioSource;
    private ParticleSystem.EmissionModule emission;
    private Vector3Int lastDirection = Vector3Int.zero;
    private float lastUsedTime = 0;
    private float chargeTime = 0;
    private bool justCompletedCharge = false;

    void Start()
    {
        spriteRenderer.enabled = false;
        emission = chargeParticle.emission;
    }
    
    void Update()
    {
        if (GameManager.state == GameManager.GameState.PAUSE) return;
        
        bool currentlyActive = GameManager.inputActions.Player.ActivateTool0.IsPressed();

        spriteRenderer.enabled = currentlyActive;
        lineRenderer.material.SetFloat("_Alpha", 1 - Mathf.Clamp01(lineRendererFadeCoefficient * (Time.time - lastUsedTime)));

        if (!currentlyActive)
        {
            if (chargeParticle.isPlaying) chargeParticle.Stop();
            if (completeChargeParticle.isPlaying) completeChargeParticle.Stop();
            chargeTime = 0;
            lastDirection = Vector3Int.zero;
            justCompletedCharge = false;
            return;
        }
        if (!chargeParticle.isPlaying) chargeParticle.Play();

        if (Time.time - lastUsedTime > 0.5) chargeTime += Time.deltaTime;
        emission.rateOverTime = new ParticleSystem.MinMaxCurve(10 + 60 * Mathf.Min(chargeTime / 2, 1));
        if (chargeTime < chargeTimeNeeded)
        {
            justCompletedCharge = false;
            return;
        }

        if (!justCompletedCharge)
        {
            completeChargeParticle.Play();
            audioSource.pitch = Random.Range(0.8f, 1.2f);
            audioSource.PlayOneShot(finishedChargeAudioClip);
            justCompletedCharge = true;
        }

        // below skipped if not active
        Vector3Int controlDirection = Vector3Int.FloorToInt(GameManager.inputActions.Player.Directional.ReadValue<Vector2>());
        if (controlDirection.x != 0)
            controlDirection = new Vector3Int(controlDirection.x, 0, 0);
        else if (controlDirection.y != 0)
            controlDirection = new Vector3Int(0, controlDirection.y, 0);

        if (
            controlDirection != Vector3.zero &&
            controlDirection != lastDirection &&
            GameManager.inputActions.Player.ActivateTool0.IsPressed()
        )
        {
            Use(controlDirection);
            chargeTime = 0;
            justCompletedCharge = false;
        }
        
        lastDirection = controlDirection;
    }

    void Use(Vector3Int direction)
    {
        RaycastHit2D hit = Physics2D.Raycast(gameObject.transform.position, (Vector3) direction);
        if (hit.collider == null) return;

        audioSource.PlayOneShot(shootAudioClip);
        
        lastUsedTime = Time.time;

        Vector3[] points = new Vector3[]
        {
            gameObject.transform.position,
            new(hit.point.x, hit.point.y, gameObject.transform.position.z)
        };
        lineRenderer.positionCount = points.Length;
        lineRenderer.SetPositions(points);

        Instantiate(hitParticleEffect, new Vector3(hit.point.x, hit.point.y, -1), Quaternion.LookRotation(new Vector3(hit.normal.x, hit.normal.y, 0)));

        Vector3Int tilePosition = Vector3Int.FloorToInt((Vector3)hit.point + ((Vector3)direction / 2));
        Tile tile = (Tile)GameManager.currentTilemap.GetTile(tilePosition);
        
        if (tile == meltableType)
        {
            Instantiate(meltingParticleEffect, GameManager.currentTilemap.layoutGrid.GetCellCenterWorld(tilePosition) + Vector3.back * 3, Quaternion.identity);
            GameManager.currentTilemap.SetTile(tilePosition, meltedType);
            SaveManager.currentSaveData.SetOverrideTile(tilePosition, meltedType);
        }

        if (SaveManager.currentSaveData.firewandUpgraded)
        {
            if (tile == upgradedMeltableType)
            {
                Instantiate(upgradedMeltingParticleEffect, GameManager.currentTilemap.layoutGrid.GetCellCenterWorld(tilePosition) + Vector3.back * 3, Quaternion.identity);
                GameManager.currentTilemap.SetTile(tilePosition, upgradedMeltedType);
            }
        }

        if (hit.transform.gameObject.CompareTag(GameUtils.TILEMAP_TAG)) return;

        if (hit.transform.gameObject.TryGetComponent<BoxController>(out var box))
            box.SetBurning(true);
        else if (hit.transform.gameObject.TryGetComponent<EnemyController>(out var enemy))
            enemy.Hit(false);
        else if (hit.transform.gameObject.TryGetComponent<HealthController>(out var healthfulThing))
            healthfulThing.Damage(1);
    }
}
