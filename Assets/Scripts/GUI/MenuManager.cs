using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.EventSystems;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private OptionsMenuManager optionsMenu;
    [SerializeField] private GameObject bgFirstFocus;
    [SerializeField] private CanvasGroup bgGroup;
    [SerializeField] public GameObject defaultPlayFirstSaveFocus;
    [SerializeField] private CanvasGroup playGroup;
    [SerializeField] private Transform content;
    [SerializeField] private GameObject savePrefab;
    private GameObject playFirstSaveFocus;
    private AsyncOperation loadSceneOperation;
    private bool hasLoadedSaves = false;

    void Start()
    {
        playFirstSaveFocus = defaultPlayFirstSaveFocus;

        loadSceneOperation = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("MainScene");
        loadSceneOperation.allowSceneActivation = false;

        StartCoroutine(RevealAfterFrame());
        StartCoroutine(SetSelectedAfterFrames(bgFirstFocus));
    }

    void LoadAllSaves()
    {
        string[] filePaths = Directory.GetFiles(SaveManager.GetSaveFolderPath(), "*.json");
        foreach (string filePath in filePaths)
        {
            try 
            {
                string json = File.ReadAllText(filePath);
                SaveManager.FileData data = JsonUtility.FromJson<SaveManager.FileData>(json);

                // Skip outdated files
                // TODO: Migration
                if (data.version < GameUtils.SAVE_FILE_VERSION) continue;
                data.version = GameUtils.SAVE_FILE_VERSION;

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
        saveEntry.transform.SetSiblingIndex(1);

        SaveEntryController controller = saveEntry.GetComponent<SaveEntryController>();
        controller.SetData(this, data);

        if (playFirstSaveFocus == null) playFirstSaveFocus = controller.GetRegularFirstFocus();
    }

    static IEnumerator SetSelectedAfterFrames(GameObject obj)
    {
        yield return null;
        EventSystem.current.SetSelectedGameObject(null);
        yield return null;
        EventSystem.current.SetSelectedGameObject(obj);
    }

    static IEnumerator RevealAfterFrame()
    {
        yield return null;
        TransitionController.SetTarget(TransitionController.CLEAR);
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
        StartCoroutine(SetSelectedAfterFrames(playFirstSaveFocus));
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

    private IEnumerator PlayGameAfterTransition()
    {
        while (!TransitionController.ReachedTarget())
            yield return null;
        loadSceneOperation.allowSceneActivation = true;
    }

    public void PlayGame(SaveManager.FileData data)
    {
        SaveManager.currentSaveData = data;
        TransitionController.SetTarget(TransitionController.COVER);
        StartCoroutine(PlayGameAfterTransition());
    }

    public void RenameFile(string oldName, SaveManager.FileData data)
    {
        string newPath = SaveManager.GetSaveFilePath(data.name);
        File.Move(SaveManager.GetSaveFilePath(oldName), newPath);
        File.WriteAllText(newPath, JsonUtility.ToJson(data));
    }

    IEnumerator ScanSaveEntriesForFirstSelectable()
    {
        playFirstSaveFocus = defaultPlayFirstSaveFocus;

        yield return null;

        for (int i = 0; i < content.childCount; i++)
        {
            if (content.GetChild(i).TryGetComponent(out SaveEntryController controller))
            {
                playFirstSaveFocus = controller.GetRegularFirstFocus();
                break;
            }
        }

        EventSystem.current.SetSelectedGameObject(playFirstSaveFocus);
    }

    public void DeleteFile(SaveManager.FileData data)
    {
        File.Delete(SaveManager.GetSaveFilePath(data.name));
        StartCoroutine(ScanSaveEntriesForFirstSelectable());
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
