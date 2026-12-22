using System.Collections.Generic;
using UnityEngine;

public class LampreyController : EnemyController
{
    public delegate void ReachedEndHandler();
    public event ReachedEndHandler ReachedEndEvent;

    [SerializeField] private List<TargetPoint> points;
    [System.Serializable] public class TargetPoint
    {
        public Vector3 point;
        public float speed;
    }
    [SerializeField] private Collider2D collide;
    [SerializeField] private LineRenderer lineBody;
    [SerializeField] private float bodyPointsLerpStrength = 1.7f;
    [SerializeField] private float bodyPointsDistanceRequired = 0.3f;
    private bool hitPlayer = false;
    private bool death = false;
    private Collider2D targetCollide;
    private readonly Vector3[] bodyPoints = new Vector3[35];
    private int currentPointIndex = 0;
    private float currentSpeed = 0;

    public override void Start()
    {
        base.Start();
        targetCollide = target.GetComponent<Collider2D>();
        currentSpeed = points[0].speed;
        
        for (int i = 0; i < bodyPoints.Length; i++)
        {
            bodyPoints[i] = transform.position;
        }
    }

    public void SetPoints(List<TargetPoint> points)
    {
        this.points = points;
        currentSpeed = points[0].speed;
    }

    void Update()
    {
        if (GameManager.state == GameManager.GameState.PAUSE) return;
        if (!GameManager.inputActions.Player.enabled) return; // during enemy arena spawns

        if (death)
        {
            for (int i = 1; i < bodyPoints.Length; i++)
            {
                bodyPoints[i] = Vector2.Lerp(bodyPoints[i], Vector2.Lerp(bodyPoints[i], bodyPoints[i - 1], bodyPointsDistanceRequired), bodyPointsLerpStrength * Time.deltaTime);
            }
            lineBody.positionCount = bodyPoints.Length;
            lineBody.SetPositions(bodyPoints);

            if (Vector3.Distance(transform.position, bodyPoints[^1]) < 30f)
                health.Damage(999); // die at the end of the path, and when contracted enough
            return;
        }
        
        if (canMove)
        {
            transform.SetPositionAndRotation(
                Vector3.MoveTowards(transform.position, points[currentPointIndex].point, currentSpeed * Time.deltaTime),
                Quaternion.Slerp(transform.rotation, Quaternion.Euler(new(0, 0, 90 + Mathf.Rad2Deg * Mathf.Atan2(points[currentPointIndex].point.y - transform.position.y, points[currentPointIndex].point.x - transform.position.x))), 0.8f * Time.deltaTime)
            );

            float targetSpeed = points[currentPointIndex].speed;
            float distance = Vector3.Distance(target.gameObject.transform.position, transform.position);
            targetSpeed += Mathf.Sin(Time.time * 2) * 1.5f;
            targetSpeed += Mathf.Min((distance * distance - 100) / 120, 5f);
            currentSpeed = Mathf.Lerp(currentSpeed, targetSpeed, 0.85f * Time.deltaTime);

            if (distance < 7f)
            {
                CameraController.Screenshake(0.5f);
            }

            if (transform.position == points[currentPointIndex].point)
            {
                currentPointIndex++;
                if (currentPointIndex >= points.Count)
                {
                    ReachedEndEvent?.Invoke();
                    bodyPointsLerpStrength *= 2;
                    death = true;
                    return;
                }
            }
        }

        bodyPoints[0] = transform.position;
        for (int i = 1; i < bodyPoints.Length; i++)
        {
            bodyPoints[i] = Vector2.Lerp(bodyPoints[i], Vector2.Lerp(bodyPoints[i], bodyPoints[i - 1], bodyPointsDistanceRequired), bodyPointsLerpStrength * Time.deltaTime);
        }

        lineBody.positionCount = bodyPoints.Length;
        lineBody.SetPositions(bodyPoints);
    }

    void FixedUpdate()
    {
        if (!hitPlayer && targetCollide.IsTouching(collide))
        {
            target.Hit(this, Vector3Int.zero, 999); // unparriable death
            hitPlayer = true;
        }
    }
}
