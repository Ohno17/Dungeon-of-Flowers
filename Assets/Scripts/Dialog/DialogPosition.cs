using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

public class DialogPosition : MonoBehaviour
{
    [TextArea] public string text;
    public Vector3 offset;
    [HideInInspector] public Vector3Int gridPosition;
    [HideInInspector] public bool alreadyRead = false;

    [SerializeField] private bool disableAfterRead = false;
    private Grid grid;

    void Start()
    {
        if (grid == null) grid = GameObject.FindGameObjectWithTag(GameUtils.TILEMAP_TAG).GetComponent<Tilemap>().layoutGrid;
        gridPosition = grid.WorldToCell(transform.position);
    }

    public string Read()
    {
        if (disableAfterRead && alreadyRead) return null;
        alreadyRead = true;
        return ProcessText(text);
    }

    string ProcessText(string text)
    {
        return text
            .Replace("[button:tool0]", GameManager.inputActions.Player.ActivateTool0.GetBindingDisplayString())
            .Replace("[button:tool1]", GameManager.inputActions.Player.ActivateTool1.GetBindingDisplayString())
            .Replace("[button:dash]", GameManager.inputActions.Player.ActivateDash.GetBindingDisplayString())
            .Replace("[flowers:floor]", SaveManager.currentSaveData.GetCurrentFlowersString())
            .Replace("[flowers:all]", SaveManager.currentSaveData.GetOverallFlowersString());
    }
}
