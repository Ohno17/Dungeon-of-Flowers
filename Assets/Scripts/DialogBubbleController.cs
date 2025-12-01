using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogBubbleController : MonoBehaviour
{
    [SerializeField] private float floatSpeed = 0.35f;
    [SerializeField] private float scaleSpeed = 5f;
    [SerializeField] private float scaleMagnitudeThreshold = 0.02f;
    [SerializeField] private Image image;
    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private LineRenderer lineRenderer;
    private static GameObject dialogBubble;
    private static LineRenderer lineRendererStatic;
    private static Vector3 targetPosition = Vector3.zero;
    private static Vector3 speakerPosition = Vector3.zero;
    private static Vector3 targetScale = Vector3.zero;

    void Awake()
    {
        dialogBubble = gameObject;
        lineRendererStatic = lineRenderer;
    }

    void Start()
    {
        lineRenderer.endWidth = 0;
        lineRenderer.positionCount = 2;
        dialogBubble.SetActive(false);
    }

    void Update()
    {
        gameObject.transform.position = Vector3.Lerp(gameObject.transform.position, targetPosition, floatSpeed * Time.deltaTime);
        gameObject.transform.localScale = Vector3.Lerp(gameObject.transform.localScale, targetScale, scaleSpeed * Time.deltaTime);

        Vector3[] points = new Vector3[]
        {
            gameObject.transform.position,
            speakerPosition
        };
        lineRenderer.SetPositions(points);
        lineRenderer.startWidth = gameObject.transform.localScale.x;

        if (targetScale == Vector3.zero && gameObject.transform.localScale.sqrMagnitude < scaleMagnitudeThreshold)
            gameObject.SetActive(false);
    }

    void LateUpdate()
    {
        Vector2 textSize = text.rectTransform.rect.size;
        image.rectTransform.sizeDelta = textSize * 1.2f;
        image.material.SetFloat("_Width", textSize.x);
        image.material.SetFloat("_Height", textSize.y);
    }

    public static void AtPosition(Vector3 speaker, Vector3 bubble)
    {
        speakerPosition = speaker;
        targetPosition = bubble;
        targetScale = Vector3.one;

        dialogBubble.transform.position = speaker;
        dialogBubble.transform.localScale = Vector3.zero;

        Vector3[] points = new Vector3[]
        {
            dialogBubble.transform.position,
            speakerPosition
        };
        
        lineRendererStatic.SetPositions(points);
        dialogBubble.SetActive(true);
    }

    public static void Hide()
    {
        targetPosition = speakerPosition;
        targetScale = Vector3.zero;
    }
}
