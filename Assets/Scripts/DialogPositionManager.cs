using UnityEngine;

public class DialogPositionManager : MonoBehaviour
{
    [SerializeField] private DialogBubbleController dialogBubble;
    private GameObject[] dialogPositions;
    
    void Start()
    {
        PlayerController.AfterMoveEvent += AfterMove;
        dialogPositions = GameObject.FindGameObjectsWithTag(GameUtils.DIALOG_TAG);
    }

    void AfterMove(object sender, Vector3Int newPosition)
    {
        bool didActivateText = false;
        foreach (GameObject dialogObject in dialogPositions)
        {
            DialogPosition dialogPosition = dialogObject.GetComponent<DialogPosition>();
            if (dialogPosition.gridPosition == newPosition)
            {
                dialogBubble.AtPosition(
                    dialogObject.transform.position + dialogPosition.offset * 0.2f,
                    dialogObject.transform.position + dialogPosition.offset,
                    dialogPosition.text
                );
                didActivateText = true;
            }
        }
        if (!didActivateText) dialogBubble.Hide();
    }
}
