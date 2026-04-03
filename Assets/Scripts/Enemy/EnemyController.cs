using Unity.VisualScripting;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public bool canMove = true;
    public HealthController health;
    public GridMover mover;
    [SerializeField] private PlayerController target;
    [SerializeField] private GameObject deathParticles;
    [SerializeField] private GameObject hitParticles;
    private float moveTimer = 0f;
    private Vector3Int lastMoveBack = Vector3Int.zero;

    void Awake()
    {
        health.DiedEvent += OnDied;
    }

    void Start()
    {
        target = GameObject.FindGameObjectWithTag(GameUtils.PLAYER_TAG).GetComponent<PlayerController>();
    }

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
                if (target.mover.gridPosition == mover.gridPosition || Random.value > 0.75)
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

    public void Hit()
    {
        health.Damage(SaveManager.currentSaveData.firewandUpgraded ? 2 : 1);
        if (health.points <= 0) Instantiate(deathParticles, transform.position + Vector3.back * 3, Quaternion.identity);
        else Instantiate(hitParticles, transform.position + Vector3.back * 3, Quaternion.identity);
    }

    public void OnDied()
    {
        health.DiedEvent -= OnDied;
        Destroy(gameObject);
    }

    public void Parry()
    {
        moveTimer = 0;
        Instantiate(hitParticles, transform.position + Vector3.back * 3, Quaternion.identity);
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
