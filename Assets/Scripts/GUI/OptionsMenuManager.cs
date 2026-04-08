using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class OptionsMenuManager : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private CanvasGroup previousGroup;
    [SerializeField] private GameObject selectedAfterOpen;
    [SerializeField] private GameObject selectedAfterClose;
    [Header("Game")]
    [SerializeField] private Toggle pauseWhenUnfocused;
    [SerializeField] private Slider screenshakeSlider;
    [SerializeField] private TMP_Text screenshakePercent;
    [Header("Audio")]
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private Slider masterSlider;
    [SerializeField] private TMP_Text masterPercent;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private TMP_Text musicPercent;
    [SerializeField] private Slider fxSlider;
    [SerializeField] private TMP_Text fxPercent;

    static IEnumerator SetSelectedAfterFrames(GameObject obj)
    {
        yield return null;
        EventSystem.current.SetSelectedGameObject(null);
        yield return null;
        EventSystem.current.SetSelectedGameObject(obj);
    }

    public void OpenOptionsMenu()
    {
        // ensure all elements are in sync with options
        pauseWhenUnfocused.isOn = OptionsManager.currentOptionsData.pauseOnUnfocus;

        screenshakeSlider.value = OptionsManager.currentOptionsData.screenshakeCoefficient;
        screenshakePercent.text = Math.Round(OptionsManager.currentOptionsData.screenshakeCoefficient * 100) + "%";

        masterSlider.value = OptionsManager.currentOptionsData.masterVolume;
        masterPercent.text = Math.Round(OptionsManager.currentOptionsData.masterVolume * 100) + "%";

        musicSlider.value = OptionsManager.currentOptionsData.musicVolume;
        musicPercent.text = Math.Round(OptionsManager.currentOptionsData.musicVolume * 100) + "%";

        fxSlider.value = OptionsManager.currentOptionsData.fxVolume;
        fxPercent.text = Math.Round(OptionsManager.currentOptionsData.fxVolume * 100) + "%";
        
        canvasGroup.alpha = 1;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
        previousGroup.interactable = false;
        previousGroup.blocksRaycasts = false;
        StartCoroutine(SetSelectedAfterFrames(selectedAfterOpen));
    }

    public void CloseOptionsMenu()
    {
        OptionsManager.SaveData();

        canvasGroup.alpha = 0;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
        previousGroup.interactable = true;
        previousGroup.blocksRaycasts = true;
        EventSystem.current.SetSelectedGameObject(selectedAfterClose);
    }

    public void HandleScreenshake(float value)
    {
        OptionsManager.currentOptionsData.screenshakeCoefficient = value;
        screenshakePercent.text = Math.Round(OptionsManager.currentOptionsData.screenshakeCoefficient * 100) + "%";
    }

    public void HandlePauseOnUnfocus(bool value)
    {
        OptionsManager.currentOptionsData.pauseOnUnfocus = value;
    }

    public void HandleMaster(float value)
    {
        OptionsManager.currentOptionsData.masterVolume = value;
        audioMixer.SetFloat("MasterVolume", Mathf.Log10(Mathf.Max(0.0001f, value)) * 20);
        masterPercent.text = Math.Round(OptionsManager.currentOptionsData.masterVolume * 100) + "%";
    }

    public void HandleMusic(float value)
    {
        OptionsManager.currentOptionsData.musicVolume = value;
        audioMixer.SetFloat("MusicVolume", Mathf.Log10(Mathf.Max(0.0001f, value)) * 20);
        musicPercent.text = Math.Round(OptionsManager.currentOptionsData.musicVolume * 100) + "%";
    }

    public void HandleFX(float value)
    {
        OptionsManager.currentOptionsData.fxVolume = value;
        audioMixer.SetFloat("FXVolume", Mathf.Log10(Mathf.Max(0.0001f, value)) * 20);
        fxPercent.text = Math.Round(OptionsManager.currentOptionsData.fxVolume * 100) + "%";
    }
}
