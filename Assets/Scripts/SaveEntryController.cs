using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SaveEntryController : MonoBehaviour
{
    [SerializeField] private TMP_InputField nameInput;
    [SerializeField] private TMP_Text playTimeText;
    private MenuManager manager;
    private SaveManager.FileData data;
    public void SetData(MenuManager manager, SaveManager.FileData data)
    {
        this.manager = manager;
        this.data = data;

        TimeSpan span = TimeSpan.FromSeconds(data.playTime);
        nameInput.text = data.name;
        playTimeText.text = string.Format("{0:00}:{1:00}:{2:00}", (int)span.TotalHours, span.Minutes, span.Seconds);
    }

    public void PlayGame()
    {
        manager.PlayGame(data);
    }

    public void DeleteFile()
    {
        manager.DeleteFile(data);
        Destroy(gameObject);
    }
}
