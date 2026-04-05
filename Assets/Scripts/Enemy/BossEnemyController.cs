using System.Collections;
using UnityEngine;

public class BossEnemyController : EnemyController
{
    private static readonly WaitForSeconds delay = new(0.2f);
    
    [Header("Values")]
    [SerializeField] private float hitDelay = -0.5f;
    [SerializeField] private float blastSpeed = 0.75f;
    
    [Header("References")]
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
    private MoveState state = MoveState.CHASE;
    enum MoveState
    {
        CHASE,
        BLAST,
        LASERS,
        HALVES
    };

    protected override void Attack()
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
            blastRenderer.material.SetFloat("_Speed", progress / 50);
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
                timeLastState = Time.time;
                state = GameUtils.GetRandomEnumValue<MoveState>();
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
            }
        }
    }

    void MoveLasers()
    {
        if (moveTimer >= 1.5f)
        {
            moveTimer = 0;
            ChangeState(MoveState.BLAST, false);
        }
    }

    void MoveHalves()
    {
        ChangeState();
    }

    void InitalizeState()
    {
        lastMoveBack = Vector3Int.zero;
        blasting = false;

        switch (state)
        {
            case MoveState.CHASE:
            case MoveState.BLAST:
            case MoveState.LASERS:
            case MoveState.HALVES:
                shieldActive = true;
                shieldRenderer.enabled = true;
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
            shieldActive = false;
            shieldRenderer.enabled = false;
            Instantiate(shieldBreakParticle, transform.position + Vector3.back * 3, Quaternion.identity);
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
