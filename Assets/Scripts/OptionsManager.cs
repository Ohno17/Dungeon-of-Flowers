using System.IO;
using UnityEngine;
using UnityEngine.Audio;

public class OptionsManager : MonoBehaviour
{
    public static OptionsData currentOptionsData = new();
    [System.Serializable] public class OptionsData
    {
        public float masterVolume = 1f;
        public float musicVolume = 0.8f;
        public float fxVolume = 0.6f;
        public bool pauseOnUnfocus = true;
        public float screenshakeCoefficient = 1f;
        public string actionOverrides = "";
    }
    [SerializeField] private AudioMixer audioMixer;
    private static bool completedSetup = false;
    private static AudioMixer audioMixerStatic;
    void Awake()
    {
        // Create inital file or read existing file
        if (DoesFileExist())
        {
            string json = File.ReadAllText(GetOptionsFilePath());
            currentOptionsData = JsonUtility.FromJson<OptionsData>(json);
        }
        else File.WriteAllText(GetOptionsFilePath(), JsonUtility.ToJson(currentOptionsData));

        if (completedSetup) return;

        audioMixerStatic = audioMixer;

        completedSetup = true;
    }

    void Start()
    {
        ApplyVolumeOptions();
    }

    public static void ApplyVolumeOptions()
    {        
        audioMixerStatic.SetFloat("MasterVolume", Mathf.Log10(Mathf.Max(0.0001f, currentOptionsData.masterVolume)) * 20);
        audioMixerStatic.SetFloat("MusicVolume", Mathf.Log10(Mathf.Max(0.0001f, currentOptionsData.musicVolume)) * 20);
        audioMixerStatic.SetFloat("FXVolume", Mathf.Log10(Mathf.Max(0.0001f, currentOptionsData.fxVolume)) * 20);
    }

    public static bool DoesFileExist()
    {
        return File.Exists(GetOptionsFilePath());
    }

    public static string GetOptionsFilePath()
    {
        return Path.Combine(Application.persistentDataPath, "options.json");
    }

    public static void SaveData()
    {
        File.WriteAllText(GetOptionsFilePath(), JsonUtility.ToJson(currentOptionsData));
    }
}
