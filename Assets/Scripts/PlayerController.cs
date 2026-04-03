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
    [SerializeField] private GameObject perfectParryParticles;
    private WaitForSeconds halfParryTimeWait;
    private float nextMoveTime = 0f;
    private bool isHolding = false;
    private GameObject currentDeathParticle;
    private Vector3Int currentMoveDirection = Vector3Int.zero; 
    private readonly List<Coroutine> pendingHits = new();

    void Awake()
    {
        GameManager.ChangeRoomEvent += ChangeRoom;
        GameManager.PuzzleResetEvent += PuzzleReset;
        GameManager.ChangeLevelEvent += ChangeTilemap;

        health.DiedEvent += Died;
        health.DamagedEvent += Damaged;

        pendingHits.Clear();
        halfParryTimeWait = new WaitForSeconds(parryTiming / 2);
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
        mover.initalPosition = mover.gridPosition;
    }

    void PuzzleReset(object sender)
    {
        mover.ResetPosition();
        ClearHits();
    }

    void ChangeTilemap(string oldLevel)
    {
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

    public void Hit(EnemyController sender, Vector3Int direction)
    {
        pendingHits.Add(StartCoroutine(FinishHit(sender, direction)));
    }

    public IEnumerator FinishHit(EnemyController sender, Vector3Int direction)
    {
        float hitTime = Time.time;
        yield return halfParryTimeWait;

        if (Math.Abs(hitTime - lyre.lastUsedTime) < (parryTiming / 2) && direction == lyre.lastUsedDirection)
        {
            if (Math.Abs(hitTime - lyre.lastUsedTime) < (perfectParryTiming / 2))
            {
                Instantiate(perfectParryParticles, transform.position + Vector3.back * 3, Quaternion.identity);
                health.Damage(-1);
            }
            lyre.lastUsedTime = -1;

            sender.Parry();
            lyre.Parry(lyre.lastUsedDirection);

            yield break;
        }

        health.Damage(1);
        if (health.points != 0) Instantiate(hitParticle, transform.position + Vector3.back * 3, Quaternion.identity);
    }

    void Damaged()
    {
        // something
    }

    void Died()
    {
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
                if (pushable.TryMove(direction)) break;
                else return false;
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
