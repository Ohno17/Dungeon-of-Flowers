using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class DialogBubbleController : MonoBehaviour
{
    public static DialogBubbleController Instance { get; private set; }
    [SerializeField] private float floatSpeed = 0.35f;
    [SerializeField] private float scaleSpeed = 5f;
    [SerializeField] private float scaleMagnitudeThreshold = 0.001f;
    [SerializeField] private Image image;
    [SerializeField] private TMP_Text text;
    [SerializeField] private LineRenderer lineRenderer;

    private Vector3 targetPosition = Vector3.zero;
    private Vector3 speakerPosition = Vector3.zero;
    private Vector3 targetScale = Vector3.zero;

    void Start()
    {
        Instance = this;
        
        lineRenderer.endWidth = 0;
        lineRenderer.positionCount = 2;

        AtPosition(new Vector3(-2, -2, -50), new Vector3(0, 0, -50), "Initialize", false);
    }

    void Update()
    {
        transform.position = Vector3.Lerp(transform.position, targetPosition, floatSpeed * Time.deltaTime);
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, scaleSpeed * Time.deltaTime);

        Vector3[] points = new Vector3[]
        {
            transform.position,
            speakerPosition
        };
        lineRenderer.SetPositions(points);
        lineRenderer.startWidth = transform.localScale.x;

        if (targetScale == Vector3.zero && transform.localScale.sqrMagnitude < scaleMagnitudeThreshold)
            gameObject.SetActive(false);
    }

    void LateUpdate()
    {
        Vector2 textSize = text.rectTransform.rect.size;
        image.rectTransform.sizeDelta = textSize * 1.2f;

        image.material.SetFloat("_Width", textSize.x);
        image.material.SetFloat("_Height", textSize.y);
    }

    public void AtPosition(Vector3 speaker, Vector3 bubble, string dialogText, bool process = true)
    {
        text.SetText(process ? ProcessText(dialogText) : dialogText);

        speakerPosition = speaker;
        targetPosition = bubble;
        targetScale = Vector3.one;

        transform.position = speaker;
        transform.localScale = Vector3.zero;

        Vector3[] points = new Vector3[]
        {
            transform.position,
            speakerPosition
        };

        lineRenderer.SetPositions(points);
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        targetPosition = speakerPosition;
        targetScale = Vector3.zero;
    }

    static string ProcessText(string text)
    {
        return text
            .Replace("[button:tool0]", GameManager.inputActions.Player.ActivateTool0.GetBindingDisplayString())
            .Replace("[button:tool1]", GameManager.inputActions.Player.ActivateTool1.GetBindingDisplayString())
            .Replace("[button:dash]", GameManager.inputActions.Player.ActivateDash.GetBindingDisplayString())
            .Replace("[button:submit]", GameManager.inputActions.UI.Submit.GetBindingDisplayString())
            .Replace("[flowers:floor]", SaveManager.currentSaveData.GetCurrentFlowersString())
            .Replace("[flowers:all]", SaveManager.currentSaveData.GetOverallFlowersString());
    }
}