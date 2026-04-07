using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public delegate void AttackHandler();
    protected event AttackHandler AttackEvent;

    public bool canMove = true;
    public bool erraticMovement = true;
    
    public HealthController health;
    public GridMover mover;
    public AudioSource audioSource;
    [SerializeField] protected PlayerController target;
    [SerializeField] private GameObject deathParticles;
    [SerializeField] private GameObject hitParticles;

    void Awake()
    {
        health.DiedEvent += OnDied;
    }

    virtual public void Start()
    {
        target = GameObject.FindGameObjectWithTag(GameUtils.PLAYER_TAG).GetComponent<PlayerController>();
    }

    virtual public void Hit(bool breaksShields)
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

    virtual protected void Attack()
    {
        AttackEvent?.Invoke();
    }

    virtual public void Parry(bool perfect)
    {
        Instantiate(hitParticles, transform.position + Vector3.back * 3, Quaternion.identity);
    }
}
