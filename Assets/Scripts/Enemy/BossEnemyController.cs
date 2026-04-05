using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossEnemyController : EnemyController
{
    private static readonly WaitForSeconds delay = new(0.2f);
    
    [Header("Values")]
    [SerializeField] private float hitDelay = -0.5f;
    [SerializeField] private float blastSpeed = 0.75f;
    [SerializeField] private List<HalfZone> halvesZones;
    [System.Serializable] private class HalfZone
    {
        public Vector3IntZone zone;
        public Vector3Int target;
    }
    
    [Header("References")]
    [SerializeField] private GameObject zoneDangerEffect;
    [SerializeField] private GameObject blast;
    [SerializeField] private Renderer blastRenderer;
    [SerializeField] private GameObject blastParticle;
    [SerializeField] private SpriteRenderer shieldRenderer;
    [SerializeField] private GameObject shieldBreakParticle;
    [SerializeField] private GameObject teleportParticle;
    [SerializeField] private AudioClip shieldBreakSound;
    private float timeLastState = -1;
    private float moveTimer = 0f;
    private Vector3Int lastMoveBack = Vector3Int.zero;
    private bool shieldActive = false;
    private bool blasting = false;
    private float startBlastTime = -1;
    private int impendingHalf = -1;
    private int halvesDone = 0;
    private MoveState state = MoveState.CHASE;
    enum MoveState
    {
        CHASE,
        BLAST,
        LASERS,
        HALVES
    };

    public override void Start()
    {
        base.Start();
        timeLastState = Time.time;
    }

    void Update()
    {
        if (GameManager.state == GameManager.GameState.PAUSE) return;

        MusicManager.Instance.ShouldPlayBossMusic();

        blast.SetActive(blasting);
        if (blasting)
        {
            float progress = (Time.time - startBlastTime) / blastSpeed;
            blastRenderer.material.SetFloat("_Alpha", progress * progress);
            blastRenderer.material.SetFloat("_Speed", progress * progress * progress / 50);
            blast.transform.localScale = Vector3.Lerp(Vector3.zero, Vector3.one * 5, progress);
        }
        
        if (canMove)
        {
            moveTimer += Time.deltaTime;
            switch (state)
            {
                case MoveState.CHASE:
                    MoveChase();
                    break;
                case MoveState.BLAST:
                    MoveBlast();
                    break;
                case MoveState.LASERS:
                    MoveLasers();
                    break;
                case MoveState.HALVES:
                    MoveHalves();
                    break;
            }

            // Make sure not doing one attack for long
            if (Time.time - timeLastState > 10f)
            {
                ChangeState();
            }
        }
    }

    void MoveChase()
    {
        if (moveTimer >= 0.4f)
        {
            moveTimer = 0;

            Vector3Int direction = Sign(target.mover.gridPosition - mover.gridPosition);
            if (target.mover.gridPosition == mover.gridPosition || (Random.value > 0.75f && erraticMovement))
            {
                direction = new Vector3Int(
                    Random.Range(-2, 3),
                    Random.Range(-2, 3),
                    0
                );
            }

            mover.Move(direction);

            if (target.mover.gridPosition == mover.gridPosition)
            {
                lastMoveBack = -direction;
                Attack();
                target.Hit(this, lastMoveBack); // hit takes the direction FROM player TO this enemy
            }
        }

        if (lastMoveBack != Vector3Int.zero && moveTimer >= 0.1)
        {
            moveTimer = 0;
            mover.Move(lastMoveBack);
            lastMoveBack = Vector3Int.zero;
        }
    }

    void MoveBlast()
    {
        if (moveTimer >= blastSpeed && blasting)
        {
            Instantiate(blastParticle, transform.position + Vector3.back * 3, Quaternion.identity);
            if (health.points <= health.maxPoints * 0.5f) SetShield(true);
            if (Vector3.Distance(target.mover.gridPosition, mover.gridPosition) <= 2.5f)
            {
                Attack();
                target.Hit(this, Sign(mover.gridPosition - target.mover.gridPosition), 2);
            }
            blasting = false;
            moveTimer = -0.5f;
        }

        if (moveTimer >= 0.1f && !blasting)
        {
            moveTimer = 0;

            Vector3Int direction = Sign(target.mover.gridPosition - mover.gridPosition);
            if (target.mover.gridPosition == mover.gridPosition || (Random.value > (shieldActive ? 0.9f : 0.7f) && erraticMovement))
            {
                direction = new Vector3Int(
                    Random.Range(-2, 3),
                    Random.Range(-2, 3),
                    0
                );
            }

            mover.Move(direction);

            if (target.mover.gridPosition == mover.gridPosition)
            {
                moveTimer = 0;
                startBlastTime = Time.time;
                blasting = true;
                Instantiate(teleportParticle, transform.position + Vector3.back * 3, Quaternion.identity);
            }
        }
    }

    void MoveLasers()
    {
        // "Phase 2 attack" - skip if not below half
        if (health.points > health.maxPoints * 0.5f)
        {
            ChangeState(MoveState.HALVES, false);
            return;
        }

        if (moveTimer >= 1.5f)
        {
            moveTimer = 0;
            ChangeState(MoveState.HALVES, false);
        }
    }

    void MoveHalves()
    {
        if (moveTimer >= 0.75f && impendingHalf == -1)
        {
            impendingHalf = Random.Range(0, health.points > health.maxPoints * 0.5f ? 2 : halvesZones.Count);
            moveTimer = 0;
            
            DangerZoneController effect = Instantiate(zoneDangerEffect, Vector3.zero, Quaternion.identity).GetComponent<DangerZoneController>();
            effect.SetData(halvesZones[impendingHalf].zone, 0.75f);
        }
        
        if (impendingHalf != -1)
        {
            if (moveTimer >= 0.75f)
            {
                foreach (Vector3Int pos in halvesZones[impendingHalf].zone.GetPositions())
                {
                    if (target.mover.gridPosition == pos)
                        target.Hit(this, Vector3Int.zero, 1);
                    Instantiate(teleportParticle, GameManager.currentTilemap.layoutGrid.GetCellCenterWorld(pos) + Vector3.back * 3, Quaternion.identity);
                }
                moveTimer = 0;
                halvesDone++;
                impendingHalf = -1;
            }

            // only first phase - boss moves to opposing side to attack
            if (health.points > health.maxPoints * 0.5f && moveTimer >= 0.5f && halvesZones[impendingHalf].target != mover.gridPosition)
            {
                mover.Move(Sign(halvesZones[impendingHalf].target - mover.gridPosition));
                moveTimer = 0.4f;
            }
        }

        if (halvesDone > (health.points > health.maxPoints * 0.5f ? 3 : 4))
            ChangeState();
    }

    void InitalizeState()
    {
        lastMoveBack = Vector3Int.zero;
        blasting = false;
        impendingHalf = -1;
        halvesDone = 0;

        switch (state)
        {
            case MoveState.CHASE:
            case MoveState.BLAST:
                SetShield(true);
                break;
            case MoveState.LASERS:
                SetShield(false);
                break;
            case MoveState.HALVES:
                SetShield(health.points < health.maxPoints * 0.5f);
                break;
        }
    }

    public override void Hit()
    {
        if (!shieldActive) 
        {
            base.Hit();
            moveTimer = hitDelay;
            ChangeState();
        }
    }

    void SetShield(bool active)
    {
        if (active != shieldActive)
            Instantiate(shieldBreakParticle, transform.position + Vector3.back * 3, Quaternion.identity);
        shieldActive = active;
        shieldRenderer.enabled = active;
    }

    void ChangeState()
    {
        ChangeState(GameUtils.GetRandomEnumValue<MoveState>());
    }

    void ChangeState(MoveState state, bool teleport = true)
    {
        timeLastState = Time.time;
        this.state = state;
        if (teleport) StartCoroutine(TeleportBack());
        else InitalizeState();
    }

    override public void Parry(bool perfect)
    {
        moveTimer = perfect ? -0.5f : 0;
        base.Parry(perfect);

        if (perfect && shieldActive)
        {
            SetShield(false);
            audioSource.PlayOneShot(shieldBreakSound);
        }
    }

    // Teleport back to the center
    IEnumerator TeleportBack()
    {
        yield return delay;
        Instantiate(teleportParticle, transform.position + Vector3.back * 3, Quaternion.identity);
        mover.ResetPosition();
        Instantiate(teleportParticle, transform.position + Vector3.back * 3, Quaternion.identity);
        InitalizeState();
    }

    Vector3Int Sign(Vector3Int vector)
    {
        return new Vector3Int(
            vector.x == 0 ? 0 : (vector.x > 0 ? 1 : -1),
            vector.y == 0 ? 0 : (vector.y > 0 ? 1 : -1),
            0
        );
    }
}
