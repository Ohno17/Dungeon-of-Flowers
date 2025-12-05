using System.Collections.Generic;
using UnityEngine;

public class DirectionalDisplay : MonoBehaviour
{
    [SerializeField] private float currentPositionSpeed = 0.5f;
    [SerializeField] private float targetPositionSpeed = 0.5f;
    [SerializeField] private List<Color> colors;
    [SerializeField] private LineRenderer line;
    private Vector3 currentPosition;
    private Vector3 targetPosition;
    private float wiggleAmount = 0f;

    void Start()
    {
        line.positionCount = 3;
        line.startWidth = 0;
        line.endWidth = 0;
    }

    void Update()
    {
        currentPosition = Vector3.Lerp(currentPosition, targetPosition, currentPositionSpeed * Time.deltaTime);
        targetPosition = Vector3.Lerp(targetPosition, Vector3.zero, targetPositionSpeed * Time.deltaTime);

        Vector3[] points = new Vector3[]
        {
            gameObject.transform.position,
            gameObject.transform.position + (currentPosition / 2),
            gameObject.transform.position + currentPosition
        };
        line.SetPositions(points);
    }

    public void SetDirection(Vector3 direction)
    {
        targetPosition = direction;
    }

    public void StartWiggle()
    {
        wiggleAmount = 1;
    }
}
