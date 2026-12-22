using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MidBossEnemyControlller : EnemyController
{
    private static readonly WaitForSeconds zoneDamageDelay = new(0.05f);
    private static readonly WaitForSeconds delay = new(0.2f);
    
    [Header("Values")]
    [SerializeField] private float hitDelay = -0.5f;
    [SerializeField] private Vector3Int arenaTopLeft;
    
    [Header("References")]
    [SerializeField] private AudioClip zoneDangerSound;
    [SerializeField] private AudioClip zoneAttackSound;
    [SerializeField] private GameObject zoneDangerEffect;
    [SerializeField] private GameObject zoneAttackEffect;
    [SerializeField] private SpriteRenderer shieldRenderer;
    [SerializeField] private GameObject shieldBreakParticle;
    [SerializeField] private GameObject teleportParticle;
    [SerializeField] private AudioClip shieldBreakSound;
    private float timeLastState = -1;
    private int zonesDone = 0;
    private bool zoneWarned = false;
    private float moveTimer = 0f;
    private Vector3Int lastMoveBack = Vector3Int.zero;
    private bool shieldActive = false;
    private MoveState state = MoveState.CHASE;
    enum MoveState
    {
        CHASE,
        ZONES
    };

    public override void Start()
    {
        base.Start();
        timeLastState = Time.time;
    }

    void Update()
    {
        if (GameManager.state == GameManager.GameState.PAUSE) return;
        
        if (canMove)
        {
            moveTimer += Time.deltaTime;
            switch (state)
            {
                case MoveState.CHASE:
                    MoveChase();
                    break;
                case MoveState.ZONES:
                    MoveZones();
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

    void MoveZones()
    {
        Vector3Int offset = new(zonesDone % 2 == 0 ? 0 : 2, 0);

        if (moveTimer >= 0.5f && !zoneWarned)
        {
            zoneWarned = true;
            moveTimer = 0f;
            for (int i = 0; i < 6; i++)
            {
                DangerZoneController effect = Instantiate(zoneDangerEffect, Vector3.zero, Quaternion.identity).GetComponent<DangerZoneController>();
                effect.SetData(new(offset + arenaTopLeft + new Vector3Int(4 * i, 0), offset + arenaTopLeft + new Vector3Int(4 * i + 1, -10)), 0.5f);
                audioSource.PlayOneShot(zoneDangerSound);
            }
        }
        
        if (zoneWarned)
        {
            if (moveTimer >= 0.5f)
            {
                for (int i = 0; i < 6; i++)
                {
                    Vector3IntZone zone = new(offset + arenaTopLeft + new Vector3Int(4 * i, 0), offset + arenaTopLeft + new Vector3Int(4 * i + 1, -10));
                    StartCoroutine(CheckZoneDamage(zone));

                    ParticleSystem effect = Instantiate(zoneAttackEffect, zone.GetWorldCenterPoint(GameManager.currentTilemap) + Vector3.back * 3, Quaternion.identity).GetComponent<ParticleSystem>();
                    ParticleSystem.ShapeModule shape = effect.shape;
                    shape.scale = new(zone.GetWidth(), zone.GetHeight(), 1);
                    effect.Play();
                }
                audioSource.PlayOneShot(zoneAttackSound);
                CameraController.Screenshake(4f);
                
                moveTimer = 0;
                zonesDone++;
                zoneWarned = false;
            }
        }

        if (zonesDone > (health.points > health.maxPoints * 0.5f ? 5 : 8))
            ChangeState();
    }

    IEnumerator CheckZoneDamage(Vector3IntZone zone)
    {
        yield return zoneDamageDelay;

        Attack();
        foreach (Vector3Int pos in zone.GetPositions())
        {
            if (target.mover.gridPosition == pos)
                target.Hit(this, Vector3Int.zero);
        }
    }

    void InitalizeState()
    {
        lastMoveBack = Vector3Int.zero;
        zoneWarned = false;
        zonesDone = 0;

        switch (state)
        {
            case MoveState.CHASE:
                SetShield(false);
                break;
            case MoveState.ZONES:
                SetShield(true);
                break;
        }
    }

    public override void Hit(bool breaksShields)
    {
        if (breaksShields) SetShield(false);

        if (!shieldActive)
        {
            base.Hit(breaksShields);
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
