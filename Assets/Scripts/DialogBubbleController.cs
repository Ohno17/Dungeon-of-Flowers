using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogBubbleController : MonoBehaviour
{
    [SerializeField] private float floatSpeed = 0.35f;
    [SerializeField] private Image image;
    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private LineRenderer lineRenderer;
    private static GameObject dialogBubble;
    private static Vector3 targetPosition = Vector3.zero;
    private static Vector3 speakerPosition = Vector3.zero;

    void Awake()
    {
        dialogBubble = gameObject;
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
        gameObject.transform.localScale = Vector3.Lerp(gameObject.transform.localScale, Vector3.one, 5f * Time.deltaTime);

        Vector3[] points = new Vector3[]
        {
            gameObject.transform.position,
            speakerPosition
        };
        lineRenderer.SetPositions(points);
        lineRenderer.startWidth = gameObject.transform.localScale.x;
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
        dialogBubble.transform.position = speaker;
        dialogBubble.transform.localScale = Vector3.zero;
        dialogBubble.SetActive(true);
    }

    public static void Hide()
    {
        dialogBubble.SetActive(false);
    }
}
