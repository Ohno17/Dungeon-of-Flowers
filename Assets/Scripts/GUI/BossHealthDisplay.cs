using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BossHealthDisplay : MonoBehaviour
{
    private const float DOWN_Y = -46f;
    private const float UP_Y = 24.4f;

    [SerializeField] private float damageEffectMultiplier = 4f;
    [SerializeField] private RectTransform rect;
    [SerializeField] private TMP_Text bossNameText;
    [SerializeField] private Image healthBar;
    private static HealthController health;
    private static BossHealthDisplay instance;
    private static float posY = DOWN_Y;
    private static float lastDamageTime = -1f;
    private const float DAMAGE_PULSE_DURATION = 0.3f;
    private float originalEdgeWidth;
    private float originalEdgeGlow;
    
    void Start()
    {
        instance = this;
        originalEdgeWidth = healthBar.material.GetFloat("_EdgeWidth");
        originalEdgeGlow = healthBar.material.GetFloat("_EdgeGlow");
        rect.anchoredPosition = new(rect.anchoredPosition.x, posY);
    }

    void Update()
    {
        if (GameManager.state == GameManager.GameState.PAUSE) return;

        posY = Mathf.Lerp(posY, health == null ? DOWN_Y : UP_Y, 0.9f * Time.deltaTime);
        rect.anchoredPosition = new(rect.anchoredPosition.x, posY);
        if (health != null)
        {
            healthBar.material.SetFloat("_Percentage", health.Percentage);
            
            // Handle damage pulse fade
            if (lastDamageTime >= 0f)
            {
                float timeSinceDamage = Time.time - lastDamageTime;
                float t = Mathf.Clamp01(timeSinceDamage / DAMAGE_PULSE_DURATION);
                float edgeWidth = Mathf.Lerp(originalEdgeWidth * damageEffectMultiplier, originalEdgeWidth, t);
                float edgeGlow = Mathf.Lerp(originalEdgeGlow * damageEffectMultiplier, originalEdgeGlow, t);
                
                healthBar.material.SetFloat("_EdgeWidth", edgeWidth);
                healthBar.material.SetFloat("_EdgeGlow", edgeGlow);
                
                if (t >= 1f)
                    lastDamageTime = -1f;
            }
        }
    }

    void OnDestroy()
    {
        if (health != null) health.DiedEvent -= Died;
    }

    public static void GoAway()
    {
        posY = DOWN_Y;
        Died();
    }

    public static void Died()
    {
        health.DiedEvent -= Died;
        health.DamagedEvent -= Damaged;
        health = null;
    }

    static void Damaged()
    {
        lastDamageTime = Time.time;
    }

    public static void AttachHealth(string name, HealthController health)
    {
        BossHealthDisplay.health = health;
        instance.bossNameText.text = name;
        health.DamagedEvent += Damaged;
        health.DiedEvent += Died;
    }
}
