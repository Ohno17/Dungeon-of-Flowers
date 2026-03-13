using UnityEngine;
using UnityEngine.UI;

public class TransitionController : MonoBehaviour
{
    public const float COVER = 0f;
    public const float CLEAR = 1f;

    [SerializeField] private Image transitionImage;
    private static readonly float transitionLerpSpeed = 11f;
    private static Material transitionMaterial;
    private static float radiusTarget = COVER;
    private static float radius = COVER;

    public void Awake()
    {
        if (transitionMaterial != null) // means it already 
        {
            Destroy(gameObject);
            return;
        }
        transitionMaterial = transitionImage.material;

        DontDestroyOnLoad(gameObject);
    }

    public void Update()
    {
        transitionMaterial.SetFloat("_Radius", radius);
        radius = Mathf.Lerp(radius, radiusTarget, Time.unscaledDeltaTime * transitionLerpSpeed);
    }

    public static void SetTarget(float target)
    {
        radiusTarget = target;
    }

    public static bool ReachedTarget()
    {
        return Mathf.Abs(radius - radiusTarget) < 0.001f;
    }
}
