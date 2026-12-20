using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossEnemyController : EnemyController
{
    private static readonly WaitForSeconds halveDelay = new(0.125f);
    private static readonly WaitForSeconds delay = new(0.2f);
    
    [Header("Values")]
    [SerializeField] private float hitDelay = -0.5f;
    [SerializeField] private float blastSpeed = 0.75f;
    [SerializeField] private HalfZone laserZone;
    [SerializeField] private List<HalfZone> halvesZones;
    [System.Serializable] private class HalfZone
    {
        public Vector3IntZone zone;
        public Vector3Int target;
    }
    
    [Header("References")]
    [SerializeField] private AudioClip laserShootSound;
    [SerializeField] private AudioClip laserChargeSound;
    [SerializeField] private LineRenderer lineRenderer;
    [SerializeField] private GameObject wand;
    [SerializeField] private GameObject chargeParticle;
    [SerializeField] private AudioClip zoneDangerSound;
    [SerializeField] private AudioClip zoneAttackSound;
    [SerializeField] private GameObject zoneDangerEffect;
    [SerializeField] private GameObject zoneAttackEffect;
    [SerializeField] private AudioClip blastAttackSound;
    [SerializeField] private AudioClip blastChargeSound;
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
    private int lastHalf = 1;
    private int halvesDone = 0;
    private int lasersShot = 0;
    private float lastShoot = -1;
    private bool laserNeedCharge = false;
    private bool lasersZoneDone = false;
    private bool lasersWarningDone = false;
    private MoveState state = MoveState.CHASE;
    enum MoveState
    {
        CHASE,
        BLAST,
        HALVES,
        LASERS
    };

    public override void Start()
    {
        base.Start();
        timeLastState = Time.time;
    }

    void Update()
    {
        if (GameManager.state == GameManager.GameState.PAUSE) return;

        lineRenderer.material.SetFloat("_Alpha", 1 - Mathf.Clamp01((Time.time - lastShoot) / 0.25f));

        blast.SetActive(blasting);
        wand.SetActive(state == MoveState.LASERS);
        if (blasting)
        {
            float progress = (Time.time - startBlastTime) / blastSpeed;
            blastRenderer.material.SetFloat("_Alpha", 1 - (progress * progress));
            blastRenderer.material.SetFloat("_Speed", progress * progress * progress / 80);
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
            if (Time.time - timeLastState > (state == MoveState.LASERS ? 20f : 10f))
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
            audioSource.PlayOneShot(blastAttackSound);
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
                audioSource.PlayOneShot(blastChargeSound);
            }
        }
    }

    void MoveHalves()
    {
        if (moveTimer >= 0.5f && impendingHalf == -1)
        {
            do
            {
                impendingHalf = Random.Range(0, health.points > health.maxPoints * 0.5f ? 2 : halvesZones.Count);
            }
            while (lastHalf == impendingHalf);
            lastHalf = impendingHalf;

            moveTimer = 0f;
            
            DangerZoneController effect = Instantiate(zoneDangerEffect, Vector3.zero, Quaternion.identity).GetComponent<DangerZoneController>();
            effect.SetData(halvesZones[impendingHalf].zone, 0.5f);
            audioSource.PlayOneShot(zoneDangerSound);
        }
        
        if (impendingHalf != -1)
        {
            if (moveTimer >= 0.5f)
            {
                HalfZone halfZone = halvesZones[impendingHalf];
                StartCoroutine(CheckHalveDamage(halfZone));

                ParticleSystem effect = Instantiate(zoneAttackEffect, halfZone.zone.GetWorldCenterPoint(GameManager.currentTilemap) + Vector3.back * 3, Quaternion.identity).GetComponent<ParticleSystem>();
                ParticleSystem.ShapeModule shape = effect.shape;
                shape.scale = new(halfZone.zone.GetWidth(), halfZone.zone.GetHeight(), 1);
                effect.Play();
                audioSource.PlayOneShot(zoneAttackSound);
                CameraController.Screenshake(4f);
                
                moveTimer = 0;
                halvesDone++;
                impendingHalf = -1;
            }

            // only first phase - boss moves to opposing side to attack
            if (health.points > health.maxPoints * 0.5f && moveTimer >= 0.45f && halvesZones[impendingHalf].target != mover.gridPosition)
            {
                mover.Move(Sign(halvesZones[impendingHalf].target - mover.gridPosition));
                moveTimer = 0.4f;
            }
        }

        if (halvesDone > (health.points > health.maxPoints * 0.5f ? 3 : 5))
            ChangeState();
    }

    IEnumerator CheckHalveDamage(HalfZone halfZone)
    {
        yield return halveDelay;

        Attack();
        foreach (Vector3Int pos in halfZone.zone.GetPositions())
        {
            if (target.mover.gridPosition == pos)
                target.Hit(this, Vector3Int.zero, 2);
        }
    }

    void MoveLasers()
    {
        // "Phase 2 attack" - skip if not below half
        if (health.points > health.maxPoints * 0.5f || lasersShot >= 4)
        {
            ChangeState();
            return;
        }

        if (!lasersWarningDone)
        {
            if (moveTimer >= 0.3f)
            {
                DangerZoneController effect = Instantiate(zoneDangerEffect, Vector3.zero, Quaternion.identity).GetComponent<DangerZoneController>();
                effect.SetData(laserZone.zone, 0.5f);
                audioSource.PlayOneShot(zoneDangerSound);
                lasersWarningDone = true;
                moveTimer = 0;
            }
            return;
        }

        if (!lasersZoneDone)
        {
            if (moveTimer >= 1.3f)
            {
                StartCoroutine(CheckHalveDamage(laserZone));
                ParticleSystem effect2 = Instantiate(zoneAttackEffect, laserZone.zone.GetWorldCenterPoint(GameManager.currentTilemap) + Vector3.back * 3, Quaternion.identity).GetComponent<ParticleSystem>();
                ParticleSystem.ShapeModule shape = effect2.shape;
                shape.scale = new(laserZone.zone.GetWidth(), laserZone.zone.GetHeight(), 1);
                effect2.Play();
                audioSource.PlayOneShot(zoneAttackSound);
                lasersZoneDone = true;
                moveTimer = -1f;
            }
            return;
        }

        if (mover.gridPosition.y != target.mover.gridPosition.y)
        {
            if (moveTimer >= 0.1f)
            {
                mover.Move(new(0, System.Math.Sign(target.mover.gridPosition.y - mover.gridPosition.y), 0));
                moveTimer = 0;
                return;
            }
        }
        else
        {
            if (laserNeedCharge)
            {
                if (moveTimer >= 0.5f)
                {
                    LaserShoot();
                    laserNeedCharge = false;
                    moveTimer = 0;
                }
                return;
            }

            if (lasersShot < 2 && moveTimer >= 0.2f)
            {
                moveTimer = 0;
                LaserStartCharge();
                return;
            }

            if (lasersShot == 2 && moveTimer >= 0.2f)
            {
                moveTimer = 0f;

                // potentially skip 3rd blast
                if (Random.value > 0.5f) return;

                LaserStartCharge();
                return;
            }

            if (lasersShot >= 3 && moveTimer >= 0.2f)
            {
                moveTimer = 0;
                LaserStartCharge();
                return;
            }
        }
    }

    void LaserStartCharge()
    {
        Instantiate(chargeParticle, transform.position + Vector3.back * 3, Quaternion.identity);
        audioSource.PlayOneShot(laserChargeSound);
        laserNeedCharge = true;
    }

    void LaserShoot()
    {
        lasersShot++;

        Vector3Int direction = new(System.Math.Sign(target.mover.gridPosition.x - mover.gridPosition.x), 0, 0);
        RaycastHit2D hit = Physics2D.Raycast(gameObject.transform.position, (Vector3) direction);
        if (hit.collider == null) return;

        Instantiate(teleportParticle, new Vector3(hit.point.x, hit.point.y, -3), Quaternion.identity);
        audioSource.PlayOneShot(laserShootSound);

        lastShoot = Time.time;

        Vector3[] points = new Vector3[]
        {
            gameObject.transform.position,
            new(hit.point.x, hit.point.y, gameObject.transform.position.z)
        };
        lineRenderer.positionCount = points.Length;
        lineRenderer.SetPositions(points);

        if (hit.transform.gameObject.CompareTag(GameUtils.PLAYER_TAG))
        {
            Attack();
            target.Hit(this, -direction);
        }
    }

    void InitalizeState()
    {
        lastMoveBack = Vector3Int.zero;
        blasting = false;
        impendingHalf = -1;
        halvesDone = 0;
        lasersShot = 0;
        lasersZoneDone = false;
        lasersWarningDone = false;
        laserNeedCharge = false;

        switch (state)
        {
            case MoveState.CHASE:
            case MoveState.BLAST:
                SetShield(true);
                break;
            case MoveState.HALVES:
                SetShield(health.points < health.maxPoints * 0.5f);
                break;
            case MoveState.LASERS:
                SetShield(false);
                break;
        }
    }

    public override void Hit(bool breaksShields)
    {
        if (breaksShields) SetShield(false);

        if (!shieldActive)
        {
            base.Hit(breaksShields);

            if (state == MoveState.LASERS) return;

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
