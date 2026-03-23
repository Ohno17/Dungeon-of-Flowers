using UnityEngine;

public class OptionsMenuManager : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;

    public void OpenOptionsMenu()
    {
        canvasGroup.alpha = 1;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
    }

    public void CloseOptionsMenu()
    {
        canvasGroup.alpha = 0;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }
}
