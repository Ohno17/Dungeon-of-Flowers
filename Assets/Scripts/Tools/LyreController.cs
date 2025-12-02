using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class LyreController : MonoBehaviour, ITool
{
    public static bool available = true;
    public bool Available => available;

    private static List<int> lastPlayed = new();
    private static readonly int MAX_SEQUENCE_LENGTH = 10;
    private Vector3Int currentDirection;
    private static Dictionary<Vector3Int, int> lookupTable = new();

    void Awake()
    {
        // initialize befroe awake!!!?
        lookupTable.Add(Vector3Int.right, 0);
        lookupTable.Add(Vector3Int.right + Vector3Int.down, 1);
        lookupTable.Add(Vector3Int.down, 2);
        lookupTable.Add(Vector3Int.left + Vector3Int.down, 3);
        lookupTable.Add(Vector3Int.left, 4);
        lookupTable.Add(Vector3Int.left + Vector3Int.up, 5);
        lookupTable.Add(Vector3Int.up, 6);
        lookupTable.Add(Vector3Int.right + Vector3Int.up, 7);
    }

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
        if (direction == Vector3Int.zero) return;
        Debug.Log(direction);
        Debug.Log(lookupTable[direction]);
        lastPlayed.Add(lookupTable[direction]);

        if (lastPlayed.Count > MAX_SEQUENCE_LENGTH)
        {
            lastPlayed.RemoveAt(0);
        }

        Debug.Log(lastPlayed.ToString());
    }

    public static void MatchSequence(int[] sequence)
    {
        foreach (int note in lastPlayed)
        {
            
        }
    }
}
