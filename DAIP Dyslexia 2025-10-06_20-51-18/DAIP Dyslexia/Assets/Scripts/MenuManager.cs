// Assets/Scripts/MenuManager.cs
using UnityEngine;

public class MenuManager : MonoBehaviour
{
    public GameObject difficultyPanel; // <-- Drag your panel here in the Inspector
    public GameObject mainMenuPanel;   // <-- Drag the parent object of your main buttons here

    private string sceneToLoad;

    void Start()
    {
        // Ensure the AudioManager exists before trying to play music
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayMusic(AudioManager.Instance.mainMenuTheme);
        }

        // Ensure the difficulty panel is hidden and the main menu is visible at start
        if (difficultyPanel != null) difficultyPanel.SetActive(false);
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
    }

    // Called by "Letter Match" button
    public void OnSelectLetterMatch()
    {
        sceneToLoad = "LetterMatch";
        ShowDifficultyPanel();
    }

    // Called by "Word Unscramble" button
    public void OnSelectWordUnscramble()
    {
        sceneToLoad = "WordUnscramble";
        ShowDifficultyPanel();
    }

    // This function will be called by all three difficulty buttons
    public void SetDifficultyAndLoad(int wordLength)
    {
        GameManager.SelectedWordLength = wordLength;
        GameManager.Instance.LoadScene(sceneToLoad);
    }

    private void ShowDifficultyPanel()
    {
        if (difficultyPanel != null) difficultyPanel.SetActive(true);
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false); // Hide main menu buttons
    }

    // In MenuManager.cs

// ... (keep your existing functions)

    public void LoadHistoryScene()
    {
        GameManager.Instance.LoadScene("HistoryScene");
    }

}