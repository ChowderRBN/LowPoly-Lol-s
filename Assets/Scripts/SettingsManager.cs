using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingsManager : MonoBehaviour
{
    [Header("Main Settings Menu")]
    public GameObject mainSettingsPanel;
    public GameObject graphicsPanel;
    public GameObject audioPanel;
    public GameObject controlsPanel;

    [Header("Graphics Settings")]
    public Toggle fullscreenToggle;

    [Header("Audio Settings")]
    public Slider masterVolumeSlider;
    public Slider sfxVolumeSlider;
    public Slider musicVolumeSlider;
    public AudioManager audioManager; // Reference to your AudioManager

    [Header("Controls Settings")]
    public Slider sensitivitySlider;
    public Toggle invertYToggle;

    private void Start()
    {
        LoadSettings();
        ShowPanel(mainSettingsPanel);

        // Hook sliders to AudioManager
        masterVolumeSlider.onValueChanged.AddListener(audioManager.SetMasterVolume);
        musicVolumeSlider.onValueChanged.AddListener(audioManager.SetMusicVolume);
        sfxVolumeSlider.onValueChanged.AddListener(audioManager.SetSFXVolume);
    }

    // Panel Switching
    public void ShowGraphics() => ShowPanel(graphicsPanel);
    public void ShowAudio() => ShowPanel(audioPanel);
    public void ShowControls() => ShowPanel(controlsPanel);
    public void ShowMain() => ShowPanel(mainSettingsPanel);

    private void ShowPanel(GameObject panelToShow)
    {
        mainSettingsPanel.SetActive(false);
        graphicsPanel.SetActive(false);
        audioPanel.SetActive(false);
        controlsPanel.SetActive(false);

        panelToShow.SetActive(true);
    }

    // Save Settings
    public void SaveSettings()
    {
        // Graphics
        PlayerPrefs.SetInt("Fullscreen", fullscreenToggle.isOn ? 1 : 0);
        Screen.fullScreen = fullscreenToggle.isOn;

        // Audio
        PlayerPrefs.SetFloat("MasterVolume", masterVolumeSlider.value);
        PlayerPrefs.SetFloat("SFXVolume", sfxVolumeSlider.value);
        PlayerPrefs.SetFloat("MusicVolume", musicVolumeSlider.value);

        // Controls
        PlayerPrefs.SetFloat("Sensitivity", sensitivitySlider.value);
        PlayerPrefs.SetInt("InvertY", invertYToggle.isOn ? 1 : 0);

        PlayerPrefs.Save();
        Debug.Log("Settings saved!");
    }

    // Load Settings
    public void LoadSettings()
    {
        // Graphics
        fullscreenToggle.isOn = PlayerPrefs.GetInt("Fullscreen", 1) == 1;
        Screen.fullScreen = fullscreenToggle.isOn;

        // Audio
        float masterVol = PlayerPrefs.GetFloat("MasterVolume", 1f);
        masterVolumeSlider.value = masterVol;
        audioManager.SetMasterVolume(masterVol);

        float sfxVol = PlayerPrefs.GetFloat("SFXVolume", 1f);
        sfxVolumeSlider.value = sfxVol;
        audioManager.SetSFXVolume(sfxVol);

        float musicVol = PlayerPrefs.GetFloat("MusicVolume", 1f);
        musicVolumeSlider.value = musicVol;
        audioManager.SetMusicVolume(musicVol);

        // Controls
        sensitivitySlider.value = PlayerPrefs.GetFloat("Sensitivity", 2f);
        invertYToggle.isOn = PlayerPrefs.GetInt("InvertY", 0) == 1;
    }

    // Apply Graphics Changes
    private void SetResolution(int resolutionIndex)
    {
        Resolution res = Screen.resolutions[resolutionIndex];
        Screen.SetResolution(res.width, res.height, fullscreenToggle.isOn);
    }

    public void OnBackClicked()
    {
        // Hide whichever subpanel is currently active
        if (graphicsPanel.activeSelf) graphicsPanel.SetActive(false);
        if (audioPanel.activeSelf) audioPanel.SetActive(false);
        if (controlsPanel.activeSelf) controlsPanel.SetActive(false);

        // Reopen the main settings panel
        mainSettingsPanel.SetActive(true);

        // Make sure all child buttons/texts are enabled
        foreach (Transform child in mainSettingsPanel.transform)
        {
            child.gameObject.SetActive(true);
        }
    }
}
