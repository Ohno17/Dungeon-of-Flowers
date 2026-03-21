
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public bool canMove = true;
    public HealthController health;
    public GridMover mover;
    [SerializeField] private PlayerController target;
    private float moveTimer = 0f;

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
                mover.Move(Sign(target.mover.gridPosition - mover.gridPosition));

                if (target.mover.gridPosition == mover.gridPosition)
                {
                    target.health.Damage(1);
                }
            }
        }
    }

    public void OnDied()
    {
        health.DiedEvent -= OnDied;
        Destroy(gameObject);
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
