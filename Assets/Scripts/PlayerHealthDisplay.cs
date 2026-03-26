using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthDisplay : MonoBehaviour
{
    [SerializeField] private HealthController playerHealth;
    [SerializeField] private RectTransform rect;
    [SerializeField] private List<Image> bubbles;
    [SerializeField] private Sprite empty;
    [SerializeField] private Sprite filled;
    private static float hideTime = 999;

    void Awake()
    {
        playerHealth.DamagedEvent += Damaged;
        Damaged();
    }
    
    void Update()
    {
        float offsetTime = (Time.time - hideTime) - 1.5f;
        if (offsetTime < 1.5f)
        {
            rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, Mathf.SmoothStep(-24, 24, offsetTime / 1.5f));
        }
    }

    void OnDestroy()
    {
        playerHealth.DamagedEvent -= Damaged;
    }

    public static void Hide()
    {
        hideTime = Time.time;
    }

    void Damaged()
    {
        for (int i = 0; i < bubbles.Count; i++)
        {
            bubbles[i].sprite = playerHealth.points >= (i + 1) ? filled : empty;
        }
    }
}
