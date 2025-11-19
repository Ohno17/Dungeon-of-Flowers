using UnityEngine;

public class FirewandController : MonoBehaviour, ITool
{   
    public void OnEnable()
    {
        Debug.Log("firwand enabled");
    }

    public void OnDisable()
    {
        Debug.Log("firewand disabled");
    }

    public void Use(Vector3Int direction)
    {
        Debug.Log(direction);
    }
}
