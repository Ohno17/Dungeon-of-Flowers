using UnityEngine;
using UnityEngine.UI;

public class TransitionController : MonoBehaviour
{
    public static float COVER = 0f;
    public static float CLEAR = 1f;

    [SerializeField] private float transitionLerpSpeed = 0.5f;
    [SerializeField] private Image image;
    private static Material transitionMaterial;
    private static float radiusTarget = CLEAR;
    private static float radius = COVER;
    
    void Start()
    {
        transitionMaterial = image.material;
    }

    void Update()
    {
        transitionMaterial.SetFloat("_Radius", radius);
        radius = Mathf.Lerp(radius, radiusTarget, Time.deltaTime * transitionLerpSpeed);
    }

    public static void SetTarget(float radiusTarget)
    {
        TransitionController.radiusTarget = radiusTarget;
    }

    public static bool ReachedTarget()
    {
        return Mathf.Abs(radius - radiusTarget) < 0.001;
    }
}
