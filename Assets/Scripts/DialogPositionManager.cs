using UnityEngine;

public class DialogPositionManager : MonoBehaviour
{
    [SerializeField] private DialogBubbleController dialogBubble;
    
    void Start()
    {
        PlayerController.AfterMoveEvent += AfterMove;
    }

    void AfterMove(object sender, Vector3Int newPosition)
    {
        bool didActivateText = false;
        foreach (GameObject dialogObject in GameObject.FindGameObjectsWithTag(GameUtils.DIALOG_TAG))
        {
            if (!dialogObject.activeInHierarchy) continue;
            
            DialogPosition dialogPosition = dialogObject.GetComponent<DialogPosition>();
            if (dialogPosition.gridPosition == newPosition)
            {
                dialogBubble.AtPosition(
                    dialogObject.transform.position + dialogPosition.offset * 0.2f,
                    dialogObject.transform.position + dialogPosition.offset,
                    dialogPosition.Read()
                );
                didActivateText = true;
            }
        }
        if (!didActivateText) dialogBubble.Hide();
    }
}
