using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class PlayerController : MonoBehaviour
{
    private static readonly WaitForSecondsRealtime deathDelay = new(0.5f);

    public delegate void AfterMoveEventHandler(object sender, Vector3Int newPosition);
    public static event AfterMoveEventHandler AfterMoveEvent;
    public delegate void DiedEventHandler();
    public static event DiedEventHandler DiedEvent;

    public static int moveDistance = 1;
    public static bool canMove = true;
    public static bool canReset = true;
    public float parryTiming = 0.5f;
    public float perfectParryTiming = 0.25f;
    public float holdDelay = 0.5f;
    public float repeatRate = 0.13f;
    public HealthController health;
    public GridMover mover;
    
    [SerializeField] private LyreController lyre;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite normalSprite;
    [SerializeField] private Sprite deadSprite;
    [SerializeField] private GameObject hitParticle;
    [SerializeField] private GameObject deathParticle;
    [SerializeField] private GameObject parryParticles;
    [SerializeField] private GameObject perfectParryParticles;
    [SerializeField] private AudioClip deathAudioClip;
    [SerializeField] private AudioSource audioSource;
    private WaitForSeconds halfParryTimeWait;
    private WaitForSeconds halfPerfectParryTimeWait;
    private float nextMoveTime = 0f;
    private bool isHolding = false;
    private GameObject currentDeathParticle;
    private Vector3Int currentMoveDirection = Vector3Int.zero; 
    private readonly List<Coroutine> pendingHits = new();
    private bool previouslyInsideContiguous = false;

    void Awake()
    {
        GameManager.ChangeRoomEvent += ChangeRoom;
        GameManager.PuzzleResetEvent += PuzzleReset;
        GameManager.ChangeLevelEvent += ChangeTilemap;

        health.DiedEvent += Died;
        health.DamagedEvent += Damaged;

        pendingHits.Clear();
        halfParryTimeWait = new WaitForSeconds((parryTiming / 2) - (perfectParryTiming / 2));
        halfPerfectParryTimeWait = new WaitForSeconds(perfectParryTiming / 2);
    }

    void Update()
    {
        bool currentCanMove = canMove && !(
            GameManager.state == GameManager.GameState.PAUSE ||
            GameManager.inputActions.Player.ActivateTool0.IsPressed() ||
            GameManager.inputActions.Player.ActivateTool1.IsPressed()
        );

        Vector3Int inputVector = Vector3Int.zero;

        Vector2 controlDirection = GameManager.inputActions.Player.Directional.ReadValue<Vector2>();
        float h = controlDirection.x;
        float v = controlDirection.y;

        if (Mathf.Abs(h) > 0.2f)
            inputVector = new Vector3Int(Sign(h), 0, 0) * moveDistance;
        else if (Mathf.Abs(v) > 0.2f)
            inputVector = new Vector3Int(0, Sign(v), 0) * moveDistance;

        if (!currentCanMove)
            StopHold();

        if (currentCanMove && inputVector != Vector3Int.zero)
        {
            if (inputVector != currentMoveDirection)
                StartHold(inputVector);
        }
        else if (inputVector == Vector3Int.zero)
            StopHold();

        if (isHolding && Time.time >= nextMoveTime)
        {
            TryMove(currentMoveDirection);
            nextMoveTime = Time.time + repeatRate;
        }
    }

    void OnDestroy()
    {
        GameManager.ChangeRoomEvent -= ChangeRoom;
        GameManager.PuzzleResetEvent -= PuzzleReset;
        GameManager.ChangeLevelEvent -= ChangeTilemap;

        health.DiedEvent -= Died;
        health.DamagedEvent -= Damaged;

        ClearHits();
    }

    void ChangeRoom(object sender, Vector3Int newRoomPosition)
    {
        // Only set for the first time in a contiguous zone
        bool currentInZone = false;
        foreach (var contiguousZone in GameManager.floorInformation.contiguousZones)
        {
            if (contiguousZone.IsWithinBounds(newRoomPosition))
            {
                currentInZone = true;
                break;
            }
        }
        if (previouslyInsideContiguous && currentInZone) return;

        previouslyInsideContiguous = currentInZone;
        mover.initalPosition = mover.gridPosition;
    }

    void PuzzleReset(object sender)
    {
        mover.ResetPosition();
        ClearHits();
    }

    void ChangeTilemap(string oldLevel)
    {
        canReset = true;
        Vector3Int spawnPos = GameManager.floorInformation.GetSceneChangeSpawnPosition(oldLevel);
        Teleport(spawnPos);
        mover.initalPosition = spawnPos;
        ClearHits();
    }

    void ClearHits()
    {
        foreach (Coroutine coroutine in pendingHits)
            StopCoroutine(coroutine);
        pendingHits.Clear();
    }

    public void Hit(EnemyController sender, Vector3Int direction, int amount = 1)
    {
        pendingHits.Add(StartCoroutine(ProcessHit(sender, direction, amount)));
    }

    IEnumerator ProcessHit(EnemyController sender, Vector3Int direction, int amount)
    {
        float hitTime = Time.time;

        yield return halfPerfectParryTimeWait;

        // Handle perfect
        bool perfect = (Math.Abs(hitTime - lyre.lastUsedTime) < (perfectParryTiming / 2)) && direction == lyre.lastUsedDirection;
        if (perfect)
        {
            Instantiate(perfectParryParticles, transform.position + Vector3.back * 3, Quaternion.identity);
            health.Damage(-1);

            FinishHitParry(sender, direction, true);
            yield break;
        }

        yield return halfParryTimeWait;

        // Handle regular/missed
        if (Math.Abs(hitTime - lyre.lastUsedTime) < (parryTiming / 2) && direction == lyre.lastUsedDirection)
        {
            FinishHitParry(sender, direction, false);
            yield break;
        }

        // No parry
        health.Damage(amount);
        if (health.points > 0) Instantiate(hitParticle, transform.position + Vector3.back * 3, Quaternion.identity);
    }

    void FinishHitParry(EnemyController sender, Vector3Int direction, bool perfect)
    {
        lyre.lastUsedTime = -1;
        Instantiate(parryParticles, transform.position + Vector3.back * 3, Quaternion.Euler(Mathf.Rad2Deg * Mathf.Atan2(lyre.lastUsedDirection.x, lyre.lastUsedDirection.y) - 90, 90, 90));
        if (sender != null) sender.Parry(perfect);
        lyre.Parry(perfect, lyre.lastUsedDirection);
    }

    void Damaged()
    {
        // something
    }

    void Died()
    {
        audioSource.PlayOneShot(deathAudioClip);
        currentDeathParticle = Instantiate(deathParticle, transform.position + Vector3.back * 3, Quaternion.identity);

        Time.timeScale = 0;
        spriteRenderer.sprite = deadSprite;

        StartCoroutine(FinishDied());
    }

    IEnumerator FinishDied()
    {
        yield return deathDelay;
        TransitionController.SetTarget(TransitionController.COVER);
        while (!TransitionController.ReachedTarget())
            yield return null;
        
        Time.timeScale = 1;
        spriteRenderer.sprite = normalSprite;
        if (currentDeathParticle != null) Destroy(currentDeathParticle);

        mover.ResetPosition();
        health.SetPoints(health.maxPoints);
        DiedEvent?.Invoke();
        AfterMoveEvent?.Invoke(this, mover.gridPosition);
        TransitionController.SetTarget(TransitionController.CLEAR);
    }

    static int Sign(float number)
    {
        return number < 0 ? -1 : (number > 0 ? 1 : 0);
    }

    void StartHold(Vector3Int direction)
    {
        if (currentMoveDirection != direction || !isHolding)
        {
            TryMove(direction);
        }
        
        isHolding = true;
        currentMoveDirection = direction;
        nextMoveTime = Time.time + holdDelay;
    }

    void StopHold()
    {
        isHolding = false;
        currentMoveDirection = Vector3Int.zero;
    }

    bool TryMove(Vector3Int direction)
    {
        if (!canMove) return false;
        if (direction.magnitude == 0) return true;
        
        Vector3Int newPosition = mover.gridPosition + direction;
        if (GameManager.currentTilemap.GetColliderType(newPosition) != Tile.ColliderType.None) return false;

        Vector3Int skippedPosition = newPosition;
        if (direction.magnitude == SpeedbootsController.SPEEDY_MULTIPLIER)
        {
            skippedPosition = mover.gridPosition + (direction / SpeedbootsController.SPEEDY_MULTIPLIER);
            Tile tile = (Tile)GameManager.currentTilemap.GetTile(skippedPosition);
            if (!SpeedbootsController.CanSkip(tile)) return false;
        }

        foreach (GameObject gameObject in GameObject.FindGameObjectsWithTag(GameUtils.PUSHABLE_TAG))
        {
            PushableController pushable = gameObject.GetComponent<PushableController>();

            if (direction.magnitude == SpeedbootsController.SPEEDY_MULTIPLIER)
            {
                if (pushable.mover.gridPosition == skippedPosition) return false;
            }

            if (pushable.mover.gridPosition == newPosition)
            {
                // can't break early here, may skip over a pushable which is blocking another pushable
                if (!pushable.TryMove(direction)) return false;
            }
        }
        
        mover.Move(direction);
        AfterMoveEvent?.Invoke(this, newPosition);
        return true;
    }

    public void Teleport(Vector3Int position)
    {
        mover.SetPositionAtomic(position);
        AfterMoveEvent?.Invoke(this, position);
    }
}
