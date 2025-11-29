using System.Collections.Generic;
using UnityEngine;

public class LyreController : MonoBehaviour, ITool
{
    public static bool available = false;
    public static List<int> lastPlayed;
    public bool Available => available;

    private Vector3Int currentDirection;

    void Update()
    {
        currentDirection = Vector3Int.FloorToInt(new Vector3(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"), 0));
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            Use(currentDirection);
        }
    }

    void OnEnable()
    {
        PlayerController.moveDistance = 0;
    }

    void OnDisable()
    {
        PlayerController.moveDistance = 1;
    }

    void Use(Vector3Int direction)
    {
        Debug.Log(direction);
    }
}
