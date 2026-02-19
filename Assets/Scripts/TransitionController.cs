using UnityEngine;
using UnityEngine.UI;

public class TransitionController : MonoBehaviour
{
    public const float COVER = 0f;
    public const float CLEAR = 1f;

    [SerializeField] private float transitionLerpSpeed = 0.5f;
    [SerializeField] private Image image;
    private Material transitionMaterial;
    private float radiusTarget = CLEAR;
    private float radius = COVER;

    void Start()
    {
        transitionMaterial = image.material;
        transitionMaterial.SetFloat("_Radius", radius);
    }

    void Update()
    {
        transitionMaterial.SetFloat("_Radius", radius);
        radius = Mathf.Lerp(radius, radiusTarget, Time.deltaTime * transitionLerpSpeed);
    }

    public void SetTarget(float radiusTarget)
    {
        this.radiusTarget = radiusTarget;
    }

    public bool ReachedTarget()
    {
        return Mathf.Abs(radius - radiusTarget) < 0.001f;
    }
}
