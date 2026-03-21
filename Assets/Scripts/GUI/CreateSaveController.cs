using TMPro;
using UnityEngine;

public class CreateSaveController : MonoBehaviour
{
    [SerializeField] private MenuManager manager;
    [SerializeField] private TMP_InputField inputField;
    [SerializeField] private TMP_Text errorText;
    public void CreateFile()
    {
        inputField.text = inputField.text.Trim();
        if (inputField.text.Length < 1)
        {
            errorText.text = "Nothing entered!";
            return;
        }
        if (inputField.text.Length > 20)
        {
            errorText.text = "Max length is 20 characters!";
            return;
        }
        if (SaveManager.DoesFileExist(inputField.text))
        {
            errorText.text = "Files cannot have the same name!";
            return;
        }

        errorText.text = "";
        manager.CreateSaveEntry(SaveManager.CreateData(inputField.text));
        inputField.text = "";
    }
}
