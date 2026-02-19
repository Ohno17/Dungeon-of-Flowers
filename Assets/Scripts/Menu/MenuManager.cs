using System.Collections;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private GameObject bgFirstFocus;
    [SerializeField] private CanvasGroup bgGroup;
    [SerializeField] private CanvasGroup playGroup;
    [SerializeField] private Transform content;
    [SerializeField] private GameObject savePrefab;
    private GameObject playFirstFocus;
    private AsyncOperation loadSceneOperation;
    private bool hasLoadedSaves = false;

    void Start()
    {
        loadSceneOperation = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("MainScene");
        loadSceneOperation.allowSceneActivation = false;
    }

    void LoadAllSaves()
    {
        string[] filePaths = Directory.GetFiles(Application.persistentDataPath, "*.json");
        foreach (string filePath in filePaths)
        {
            try 
            {
                string json = File.ReadAllText(filePath);
                SaveManager.FileData data = JsonUtility.FromJson<SaveManager.FileData>(json);
                if (data != null) CreateSaveEntry(data);
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Failed to load {filePath}: {e.Message}");
            }
        }
    }

    public void CreateSaveEntry(SaveManager.FileData data)
    {
        GameObject saveEntry = Instantiate(savePrefab, content);

        SaveEntryController controller = saveEntry.GetComponent<SaveEntryController>();
        controller.SetData(this, data);
        
        if (playFirstFocus == null) playFirstFocus = controller.getRegularFirstFocus();
    }

    IEnumerator SetSelectedAfterFrame(GameObject obj)
    {
        yield return null;
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(obj);
    }
    
    public void OpenSaves()
    {
        playGroup.alpha = 1;
        playGroup.interactable = true;
        playGroup.blocksRaycasts = true;
        bgGroup.interactable = false;
        bgGroup.blocksRaycasts = false;

        if (!hasLoadedSaves)
        {
            LoadAllSaves();
            hasLoadedSaves = true;
        }
        StartCoroutine(SetSelectedAfterFrame(playFirstFocus));
    }

    public void CloseSaves()
    {
        playGroup.alpha = 0;
        playGroup.interactable = false;
        playGroup.blocksRaycasts = false;
        bgGroup.interactable = true;
        bgGroup.blocksRaycasts = true;

        EventSystem.current.SetSelectedGameObject(bgFirstFocus);
    }

    public void PlayGame(SaveManager.FileData data)
    {
        SaveManager.currentSaveData = data;
        loadSceneOperation.allowSceneActivation = true;
    }

    public void RenameFile(string oldName, SaveManager.FileData data)
    {
        string newPath = SaveManager.GetFilePath(data.name);
        File.Move(SaveManager.GetFilePath(oldName), newPath);
        File.WriteAllText(newPath, JsonUtility.ToJson(data));
    }

    public void DeleteFile(SaveManager.FileData data)
    {
        File.Delete(SaveManager.GetFilePath(data.name));
        EventSystem.current.SetSelectedGameObject(playFirstFocus);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
