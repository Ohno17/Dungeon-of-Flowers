using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthDisplay : MonoBehaviour
{
    [SerializeField] HealthController playerHealth;
    [SerializeField] List<Image> bubbles;
    [SerializeField] Sprite empty;
    [SerializeField] Sprite filled;

    public void Awake()
    {
        playerHealth.DamagedEvent += Damaged;
        Damaged();
    }

    void OnDestroy()
    {
        playerHealth.DamagedEvent -= Damaged;
    }

    void Damaged()
    {
        for (int i = 0; i < bubbles.Count; i++)
        {
            bubbles[i].sprite = playerHealth.points >= (i + 1) ? filled : empty;
        }
    }
}
