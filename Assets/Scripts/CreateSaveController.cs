using TMPro;
using UnityEngine;

public class CreateSaveController : MonoBehaviour
{
    [SerializeField] private TMP_InputField inputField;
    [SerializeField] private TMP_Text errorText;
    public void CreateFile()
    {
        if (inputField.text.Length < 1)
        {
            errorText.text = "No name entered!";
            return;
        }
        if (inputField.text.Length > 20)
        {
            errorText.text = "Max length is 20 characters!";
            return;
        }

        errorText.text = "";
        SaveManager.CreateData(inputField.text);
    }
}
