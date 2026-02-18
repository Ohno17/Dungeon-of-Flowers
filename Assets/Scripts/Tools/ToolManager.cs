using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class ToolManager : MonoBehaviour
{
    public static bool emptyHands = true;
    [SerializeField] private List<GameObject> tools;
    [SerializeField] private GameObject abilityTool;
    [SerializeField] private InputAction toolZeroAction;
    [SerializeField] private InputAction toolOneAction;
    [SerializeField] private InputAction toolTwoAction;
    private InputSystem_Actions inputActions;
    private GameObject equipped;
    private ITool toolComponent;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inputActions = new InputSystem_Actions();
        inputActions.Enable();

        if (abilityTool.GetComponent<ITool>().Available)
        {
            abilityTool.SetActive(true);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (inputActions.Player.EquipTool0.WasPressedThisFrame()) TryEquipTool(0);
        if (inputActions.Player.EquipTool1.WasPressedThisFrame()) TryEquipTool(1);
    }

    void TryEquipTool(int index)
    {
        if (GameObject.ReferenceEquals(equipped, tools[index]))
        {
            // Unequip when same
            equipped.SetActive(false);
            equipped = null;
            toolComponent = null;
            emptyHands = true;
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
            else
            {
                emptyHands = false;
                equipped.SetActive(true);
            }
        }
    }
}
