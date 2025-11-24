using System.Collections.Generic;
using UnityEngine;

public class ToolManager : MonoBehaviour
{
    public static GameObject equipped;
    [HideInInspector] public static ITool toolComponent;

    [SerializeField] private List<GameObject> tools;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) TryEquipTool(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) TryEquipTool(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) TryEquipTool(2);

        if (Input.GetKey(KeyCode.LeftShift) && equipped != null)
        {
            if (Input.GetKeyDown(KeyCode.A)) toolComponent.Use(Vector3Int.left);
            if (Input.GetKeyDown(KeyCode.D)) toolComponent.Use(Vector3Int.right);
            if (Input.GetKeyDown(KeyCode.W)) toolComponent.Use(Vector3Int.up);
            if (Input.GetKeyDown(KeyCode.S)) toolComponent.Use(Vector3Int.down);
        }
    }

    void TryEquipTool(int index)
    {
        if (GameObject.ReferenceEquals(equipped, tools[index]))
        {
            // Unequip when same
            equipped.SetActive(false);
            equipped = null;
            toolComponent = null;
            return;
        }

        if (equipped != null)
        {
            // Swap one to another
            toolComponent = tools[index].GetComponent<ITool>();
            if (toolComponent.Available)
            {
                equipped.SetActive(false);
                equipped = tools[index];
                equipped.SetActive(true);
            }
            else toolComponent = equipped.GetComponent<ITool>();
        }
        else
        {
            // Equip from empty
            equipped = tools[index];
            toolComponent = equipped.GetComponent<ITool>();
            if (!toolComponent.Available)
            {
                equipped = null;
                toolComponent = null;
            }
            else equipped.SetActive(true);
        }
    }
}
