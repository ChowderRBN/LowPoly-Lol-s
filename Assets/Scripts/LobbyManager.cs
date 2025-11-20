using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LobbyManager : MonoBehaviour
{
    [Header("Game Modes")]
    public Button ffaBtn;
    public Button vsAiBtn;
    public Button tdmBtn;
    public Button sndBtn;
    public TMP_Text selectedModeText;

    [HideInInspector]
    public string selectedMode = "FFA";

    [Header("Character Preview")]
    public Transform previewPoint;             // Where the model appears
    public GameObject[] characterPrefabs;      // Array of character models
    private GameObject currentModel;
    private int selectedCharacterIndex = 0;

    [Header("Loadouts / Abilities")]
    public string selectedWeapon = "Pistol";
    public string selectedSkill = "Dash";

    [Header("Start Button")]
    public Button startMatchBtn;

    void Start()
    {
        // Load saved selections
        selectedCharacterIndex = PlayerPrefs.GetInt("CharacterIndex", 0);
        selectedMode = PlayerPrefs.GetString("GameMode", "FFA");

        // Game mode buttons
        ffaBtn.onClick.AddListener(() => SelectMode("FFA"));
        vsAiBtn.onClick.AddListener(() => SelectMode("VS AI"));
        tdmBtn.onClick.AddListener(() => SelectMode("TDM"));
        sndBtn.onClick.AddListener(() => SelectMode("S&D"));

        UpdateModeText();

        // Start button
        startMatchBtn.onClick.AddListener(StartMatch);

        // Show character
        ShowCharacter(selectedCharacterIndex);
    }

    #region Game Mode
    void SelectMode(string mode)
    {
        selectedMode = mode;
        UpdateModeText();

        // Save selection
        PlayerPrefs.SetString("GameMode", selectedMode);
        PlayerPrefs.Save();

        Debug.Log("Selected mode: " + selectedMode);
    }

    void UpdateModeText()
    {
        if (selectedModeText != null)
            selectedModeText.text = "Selected Mode: " + selectedMode;
    }
    #endregion

    #region Character Preview
    public void NextCharacter()
    {
        selectedCharacterIndex = (selectedCharacterIndex + 1) % characterPrefabs.Length;
        ShowCharacter(selectedCharacterIndex);

        // Save selection
        PlayerPrefs.SetInt("CharacterIndex", selectedCharacterIndex);
        PlayerPrefs.Save();
    }

    public void PreviousCharacter()
    {
        selectedCharacterIndex--;
        if (selectedCharacterIndex < 0)
            selectedCharacterIndex = characterPrefabs.Length - 1;
        ShowCharacter(selectedCharacterIndex);

        // Save selection
        PlayerPrefs.SetInt("CharacterIndex", selectedCharacterIndex);
        PlayerPrefs.Save();
    }

    void ShowCharacter(int index)
    {
        if (characterPrefabs == null || characterPrefabs.Length == 0)
        {
            Debug.LogError("No character prefabs assigned!");
            return;
        }

        if (previewPoint == null)
        {
            Debug.LogError("PreviewPoint is not assigned!");
            return;
        }

        if (currentModel != null)
            Destroy(currentModel);

        if (characterPrefabs[index] != null)
        {
            currentModel = Instantiate(characterPrefabs[index], previewPoint.position, Quaternion.identity);
            currentModel.transform.localRotation = Quaternion.Euler(0, 180, 0); // face camera
        }
        else
        {
            Debug.LogError("Character prefab at index " + index + " is null!");
        }
    }
    #endregion
    #region Loadouts
    public void SetWeapon(string weapon)
    {
        selectedWeapon = weapon;
        PlayerPrefs.SetString("Weapon", selectedWeapon);
        PlayerPrefs.Save();
        Debug.Log("Selected Weapon: " + selectedWeapon);
    }

    public void SetSkill(string skill)
    {
        selectedSkill = skill;
        PlayerPrefs.SetString("Skill", selectedSkill);
        PlayerPrefs.Save();
        Debug.Log("Selected Skill: " + selectedSkill);
    }
    #endregion

    #region Start Match
    public void StartMatch()
    {
        Debug.Log("Starting match!");
        Debug.Log("Mode: " + selectedMode);
        Debug.Log("Character Index: " + selectedCharacterIndex);
        Debug.Log("Weapon: " + selectedWeapon + " | Skill: " + selectedSkill);

        // TODO: integrate with Photon Fusion or offline AI match logic
    }
    #endregion
}
