using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SaveEntryController : MonoBehaviour
{
    [SerializeField] private TMP_InputField nameInput;
    [SerializeField] private TMP_Text nameInputErrorText;
    [SerializeField] private TMP_Text playTimeText;
    private MenuManager manager;
    private SaveManager.FileData data;
    private string beforeEditName;

    public void SetData(MenuManager manager, SaveManager.FileData data)
    {
        this.manager = manager;
        this.data = data;

        TimeSpan span = TimeSpan.FromSeconds(data.playTime);
        nameInput.text = data.name;
        playTimeText.text = string.Format("{0:00}:{1:00}:{2:00}, {3} flowers", (int)span.TotalHours, span.Minutes, span.Seconds, data.GetOverallFlowers());
    }

    public void PlayGame()
    {
        manager.PlayGame(data);
    }

    public void RenameFileEnd()
    {
        if (nameInput.text == data.name) return;
        if (nameInput.text.Length < 1)
        {
            nameInputErrorText.text = "Nothing entered!";
            return;
        }
        if (nameInput.text.Length > 20)
        {
            nameInputErrorText.text = "Max length is 20 characters!";
            return;
        }
        if (SaveManager.DoesFileExist(nameInput.text))
        {
            nameInputErrorText.text = "Files cannot have the same name!";
            return;
        }

        nameInputErrorText.text = "";
        string oldName = data.name;
        data.name = nameInput.text;
        manager.RenameFile(oldName, data);
    }

    public void DeleteFile()
    {
        manager.DeleteFile(data);
        Destroy(gameObject);
    }
}
