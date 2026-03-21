using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SaveEntryController : MonoBehaviour
{
    [SerializeField] private CanvasGroup regularGroup;
    [SerializeField] private GameObject regularFirstFocus;
    [SerializeField] private CanvasGroup deleteGroup;
    [SerializeField] private GameObject deleteFirstFocus;
    [SerializeField] private TMP_InputField nameInput;
    [SerializeField] private TMP_Text nameInputErrorText;
    [SerializeField] private TMP_Text playTimeText;
    private MenuManager manager;
    private SaveManager.FileData data;

    public GameObject GetRegularFirstFocus()
    {
        return regularFirstFocus;
    }

    IEnumerator SetSelectedAfterFrames(GameObject obj)
    {
        yield return null;
        EventSystem.current.SetSelectedGameObject(null);
        yield return null;
        EventSystem.current.SetSelectedGameObject(obj);
    }

    public void SetData(MenuManager manager, SaveManager.FileData data)
    {
        this.manager = manager;
        this.data = data;

        TimeSpan span = TimeSpan.FromSeconds(data.playTime);
        nameInput.text = data.name;
        playTimeText.text = data.playTime != 0 ? string.Format(
            "{0:00}:{1:00}:{2:00}, {3} flowers",
            (int)span.TotalHours,
            span.Minutes,
            span.Seconds,
            data.GetOverallFlowers()
        ) : "Empty";
    }

    public void PlayGame()
    {
        manager.PlayGame(data);
    }

    public void RenameFileEnd()
    {
        nameInput.text = nameInput.text.Trim();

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

    public void OpenDeleteGroup()
    {
        regularGroup.alpha = 0;
        regularGroup.blocksRaycasts = false;
        regularGroup.interactable = false;
        deleteGroup.alpha = 1;
        deleteGroup.blocksRaycasts = true;
        deleteGroup.interactable = true;

        StartCoroutine(SetSelectedAfterFrames(deleteFirstFocus));
    }

    public void CloseDeleteGroup()
    {
        regularGroup.alpha = 1;
        regularGroup.blocksRaycasts = true;
        regularGroup.interactable = true;
        deleteGroup.alpha = 0;
        deleteGroup.blocksRaycasts = false;
        deleteGroup.interactable = false;

        StartCoroutine(SetSelectedAfterFrames(regularFirstFocus));
    }

    public void DeleteFile()
    {
        manager.DeleteFile(data);
        Destroy(gameObject);
    }
}
