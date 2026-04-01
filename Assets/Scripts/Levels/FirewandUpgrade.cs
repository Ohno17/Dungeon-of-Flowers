using System.Collections;
using UnityEngine;

public class FirewandUpgrade : MonoBehaviour, ITriggerable
{
    private static readonly WaitForSeconds delay = new(0.3f);

    [SerializeField] private DialogBubbleController dialogBubbleController;
    [SerializeField] private GameObject ghost;
    private GridMover ghostMover;
    
    void Start()
    {
        dialogBubbleController = FindAnyObjectByType<DialogBubbleController>();
        ghostMover = ghost.GetComponent<GridMover>();
        ghost.SetActive(false);
    }

    public IEnumerator Trigger()
    {
        if (SaveManager.currentSaveData.firewandUpgraded) yield break;
        SaveManager.currentSaveData.firewandUpgraded = true;

        GameManager.inputActions.Player.Disable();
        GameManager.inputActions.UI.Enable();

        ghost.SetActive(true);

        for (int i = 0; i < 3; i++)
        {
            ghostMover.Move(new(0, -1));
            yield return delay;
        }

        Vector3 speakerPosition = ghost.transform.position + Vector3.back * 3;

        dialogBubbleController.AtPosition(speakerPosition, speakerPosition + Vector3.left * 3 + Vector3.down * 2, "Do you remember me? <sprite=0>\n\n[[button:submit]]");
        while (!GameManager.inputActions.UI.Submit.WasReleasedThisFrame() || (GameManager.state == GameManager.GameState.PAUSE)) yield return null;
        dialogBubbleController.Hide();
        yield return delay;

        dialogBubbleController.AtPosition(speakerPosition, speakerPosition + Vector3.left * 3 + Vector3.down * 2, "I imbued your fire-wand with the power to temporarily blast through the Rot. <sprite=0>");
        while (!GameManager.inputActions.UI.Submit.WasReleasedThisFrame() || (GameManager.state == GameManager.GameState.PAUSE)) yield return null;
        dialogBubbleController.Hide();
        yield return delay;

        dialogBubbleController.AtPosition(speakerPosition, speakerPosition + Vector3.left * 3 + Vector3.down * 2, "Prove to me that this hasn't been a mistake. <sprite=0>");
        while (!GameManager.inputActions.UI.Submit.WasReleasedThisFrame() || (GameManager.state == GameManager.GameState.PAUSE)) yield return null;
        dialogBubbleController.Hide();

        for (int i = 0; i < 3; i++)
        {
            ghostMover.Move(new(0, 1));
            yield return delay;
        }

        ghost.SetActive(false);

        GameManager.inputActions.Player.Enable();
        GameManager.inputActions.UI.Disable();
    }
}
