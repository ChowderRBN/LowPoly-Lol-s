using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleManager : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject settingsPanel; // Assign in Inspector

    // Called when clicking the Play button
    public void OnPlayClicked()
    {
        SceneManager.LoadScene("Lobby"); // Loads the customization & game mode selection scene
    }

    // Called when clicking the Settings button
    public void OnSettingsClicked()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(true);
        else
            Debug.LogWarning("Settings panel is not assigned in TitleManager!");
    }

    // Called when clicking the Quit button
    public void OnQuitClicked()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // Stops play mode if in editor
#endif
    }
}
