using UnityEngine;

public class CloseSettings : MonoBehaviour
{
    public GameObject settingsPanel;     // Entire settings root
    public GameObject mainMenuPanel;     // Titlescreen (Play, Settings, Quit)

    public void CloseToMenu()
    {
        // Fully disable the settings object
        settingsPanel.SetActive(false);

        // Re-enable main menu UI
        mainMenuPanel.SetActive(true);

        Debug.Log("Settings fully closed.");
    }
}
