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
    public AudioManager audioManager; // Using AudioManager now

    [Header("Controls Settings")]
    public Slider sensitivitySlider;
    public Toggle invertYToggle;

    private void Start()
    {
        LoadSettings();

        // Do NOT open settings on start
        mainSettingsPanel.SetActive(false);
        graphicsPanel.SetActive(false);
        audioPanel.SetActive(false);
        controlsPanel.SetActive(false);

        // Add listeners to apply volume in real-time
        masterVolumeSlider.onValueChanged.AddListener(UpdateVolumes);
        musicVolumeSlider.onValueChanged.AddListener(UpdateVolumes);
        sfxVolumeSlider.onValueChanged.AddListener(UpdateVolumes);
    }

    private void UpdateVolumes(float _ = 0)
    {
        if (audioManager != null)
        {
            audioManager.SetMasterVolume(masterVolumeSlider.value);
            audioManager.SetMusicVolume(musicVolumeSlider.value);
            audioManager.SetSFXVolume(sfxVolumeSlider.value);
        }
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

        float sfxVol = PlayerPrefs.GetFloat("SFXVolume", 1f);
        sfxVolumeSlider.value = sfxVol;

        float musicVol = PlayerPrefs.GetFloat("MusicVolume", 1f);
        musicVolumeSlider.value = musicVol;

        // Apply volumes with master multiplier
        if (audioManager != null)
        {
            audioManager.SetVolumes(masterVol, musicVol, sfxVol);
        }

        // Controls
        sensitivitySlider.value = PlayerPrefs.GetFloat("Sensitivity", 2f);
        invertYToggle.isOn = PlayerPrefs.GetInt("InvertY", 0) == 1;
    }

    // Called when pressing “Back” inside settings
    public void OnBackClicked()
    {
        graphicsPanel.SetActive(false);
        audioPanel.SetActive(false);
        controlsPanel.SetActive(false);
        mainSettingsPanel.SetActive(true);
    }

    // Called to fully close settings and return to main menu
    public void CloseCompletely(GameObject mainMenuPanel)
    {
        mainSettingsPanel.SetActive(false);
        graphicsPanel.SetActive(false);
        audioPanel.SetActive(false);
        controlsPanel.SetActive(false);

        mainMenuPanel.SetActive(true);
        Debug.Log("Closed settings and returned to Main Menu");
    }
}
