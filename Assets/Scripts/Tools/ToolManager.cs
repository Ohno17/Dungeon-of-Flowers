using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class ToolManager : MonoBehaviour
{
    public static GameObject equipped;
    [HideInInspector] public static ITool toolComponent;

    [SerializeField] private List<GameObject> tools;
    [SerializeField] private InputAction toolZeroAction;
    [SerializeField] private InputAction toolOneAction;
    [SerializeField] private InputAction toolTwoAction;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        toolZeroAction.Enable();
        toolOneAction.Enable();
        toolTwoAction.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        if (toolZeroAction.WasPressedThisFrame()) TryEquipTool(0);
        if (toolOneAction.WasPressedThisFrame()) TryEquipTool(1);
        if (toolTwoAction.WasPressedThisFrame()) TryEquipTool(2);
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
