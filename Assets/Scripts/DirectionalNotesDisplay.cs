using UnityEngine;

public class DirectionalNotesDisplay : MonoBehaviour
{
    [SerializeField] private Vector3 originOffset;
    [SerializeField] private float currentPositionSpeed = 0.5f;
    [SerializeField] private float targetPositionSpeed = 0.5f;
    [SerializeField] private float radius = 1.33f;
    [SerializeField] private float wiggleFrictionSpeed = 0.5f;
    [SerializeField] private float baseWiggleSpeed = 800;
    [SerializeField] private float wiggleSpeedIncrement = 200;
    [SerializeField] private LineRenderer line;
    private Vector3 currentPosition;
    private Vector3 targetPosition;
    private float wiggleAmount = 0f;
    private float radiusMultiplier = 1f;

    void Start()
    {
        line.positionCount = 2;
    }

    void Update()
    {
        currentPosition = Vector3.Lerp(currentPosition, targetPosition, currentPositionSpeed * Time.deltaTime);
        targetPosition = Vector3.Lerp(targetPosition, Vector3.zero, targetPositionSpeed * Time.deltaTime);
        wiggleAmount = Mathf.Lerp(wiggleAmount, 0, wiggleFrictionSpeed * Time.deltaTime);

        line.material.SetFloat("_Wiggle", wiggleAmount);
        line.material.SetFloat("_Alpha", currentPosition.magnitude / (radius * radiusMultiplier));

        Vector3[] points = new Vector3[]
        {
            gameObject.transform.position + originOffset,
            gameObject.transform.position + originOffset + currentPosition
        };
        line.SetPositions(points);
    }

    public void SetDirection(Vector3 direction)
    {
        radiusMultiplier = 1;
        targetPosition = direction.normalized * (radius * radiusMultiplier);
    }

    public void SetDirection(Vector3 direction, float radiusMultiplier)
    {
        this.radiusMultiplier = radiusMultiplier;
        targetPosition = direction.normalized * (radius * radiusMultiplier);
    }

    public void SetDirectionAtomic(Vector3 direction)
    {
        targetPosition = direction.normalized * radius;
        currentPosition = targetPosition;
    }

    public void StartWiggle(float speedFactor = 0)
    {
        line.material.SetFloat("_WiggleSpeed", baseWiggleSpeed + (speedFactor * wiggleSpeedIncrement));
        wiggleAmount = 1;
    }

    public void Reset()
    {
        currentPosition = Vector3.zero;
        targetPosition = Vector3.zero;
    }
}
