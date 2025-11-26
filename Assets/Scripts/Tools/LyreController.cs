using UnityEngine;

public class LyreController : MonoBehaviour, ITool
{
    public static bool available = false;
    public bool Available => available;

    void Update()
    {
        
    }

    void OnEnable()
    {
        PlayerController.moveDistance = 0;
    }

    void OnDisable()
    {
        PlayerController.moveDistance = 1;
    }
}
