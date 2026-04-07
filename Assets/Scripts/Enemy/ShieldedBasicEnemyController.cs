using UnityEngine;

public class ShieldedBasicEnemyController : EnemyController
{
    [SerializeField] private SpriteRenderer shieldRenderer;
    [SerializeField] private GameObject shieldBreakParticle;
    [SerializeField] private AudioClip shieldBreakSound;
    private float moveTimer = 0f;
    private Vector3Int lastMoveBack = Vector3Int.zero;
    private bool shieldActive = true;

    void Update()
    {
        if (GameManager.state == GameManager.GameState.PAUSE) return;
        
        if (canMove)
        {
            moveTimer += Time.deltaTime;
            if (moveTimer >= 1)
            {
                moveTimer = 0;

                Vector3Int direction = Sign(target.mover.gridPosition - mover.gridPosition);
                if (target.mover.gridPosition == mover.gridPosition || (Random.value > 0.75 && erraticMovement))
                {
                    direction = new Vector3Int(
                        Random.Range(-1, 2), 
                        Random.Range(-1, 2), 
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
    }

    public override void Hit(bool breaksShields)
    {
        if (breaksShields) SetShield(false);
        if (!shieldActive) base.Hit(breaksShields);
    }

    void SetShield(bool active)
    {
        if (active != shieldActive)
            Instantiate(shieldBreakParticle, transform.position + Vector3.back * 3, Quaternion.identity);
        shieldActive = active;
        shieldRenderer.enabled = active;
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

    Vector3Int Sign(Vector3Int vector)
    {
        return new Vector3Int(
            vector.x == 0 ? 0 : (vector.x > 0 ? 1 : -1),
            vector.y == 0 ? 0 : (vector.y > 0 ? 1 : -1),
            vector.z == 0 ? 0 : (vector.z > 0 ? 1 : -1)
        );
    }
}
