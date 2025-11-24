using UnityEngine;

public class LyreController : MonoBehaviour, ITool
{
    public static bool available = false;
    public bool Available => available;

    public void OnEnable()
    {
        PlayerController.moveDistance = 0;
    }

    public void OnDisable()
    {
        PlayerController.moveDistance = 1;
    }

    public void Use(Vector3Int direction)
    {
        
    }
}
