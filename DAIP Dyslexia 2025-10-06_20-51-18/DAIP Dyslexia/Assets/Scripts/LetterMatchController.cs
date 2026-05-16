// Assets/Scripts/LetterMatchController.cs
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;

public class LetterMatchController : MonoBehaviour {
    [Header("UI Elements")]
    public TextMeshProUGUI targetText;
    public Button[] optionButtons;
    public Image[] lifeHearts;
    public Button skipButton;

    [Header("Game Data")]
    public TextAsset vocabularyFile;

    [Header("Pause Menu UI")]
    public GameObject pauseMenuPanel;

    private List<string> remainingWords;
    private string currentWord;
    private char correctLetter;
    private int lives = 3;
    private int correctAnswers = 0;
    private int incorrectAnswers = 0;
    private int skips = 0;
    private float sessionStartTime;
    private ReactionTimer timer;

    void Start() {
        timer = FindAnyObjectByType<ReactionTimer>();
        sessionStartTime = Time.time;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayMusic(AudioManager.Instance.gameTheme);
        }

        if (vocabularyFile != null) {
            string[] allWords = vocabularyFile.text.Split(new[] { "\r\n", "\r", "\n" }, System.StringSplitOptions.RemoveEmptyEntries);
            remainingWords = allWords.Where(word => word.Trim().Length == GameManager.SelectedWordLength).ToList();
            if (remainingWords.Count == 0) {
                Debug.LogWarning($"No words of length {GameManager.SelectedWordLength} found in vocabulary file! Please add some.");
            }
        } else {
            Debug.LogError("Vocabulary file not assigned in the Inspector!");
            remainingWords = new List<string>();
        }
        
        for (int i = 0; i < optionButtons.Length; i++) {
            int buttonIndex = i;
            optionButtons[i].onClick.RemoveAllListeners();
            optionButtons[i].onClick.AddListener(() => OnOptionClicked(buttonIndex));
        }

        if (skipButton != null) {
            skipButton.onClick.RemoveAllListeners();
            skipButton.onClick.AddListener(OnSkip);
        }
        
        NextWord();
    }
    
    void NextWord() {
        if (remainingWords.Count == 0) {
            EndGame(true);
            return;
        }

        int wordIndex = Random.Range(0, remainingWords.Count);
        currentWord = remainingWords[wordIndex];
        remainingWords.RemoveAt(wordIndex);

        char[] displayChars = currentWord.ToCharArray();
        int blankIndex = Random.Range(0, currentWord.Length);
        correctLetter = displayChars[blankIndex];
        displayChars[blankIndex] = '_';
        targetText.text = new string(displayChars);

        List<char> options = new List<char> { correctLetter };
        string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        while (options.Count < optionButtons.Length) {
            char distractor = alphabet[Random.Range(0, alphabet.Length)];
            if (!options.Contains(distractor) && distractor != correctLetter) {
                options.Add(distractor);
            }
        }

        options = options.OrderBy(x => Random.value).ToList();
        for (int i = 0; i < optionButtons.Length; i++) {
            optionButtons[i].GetComponentInChildren<TextMeshProUGUI>().text = options[i].ToString();
        }

        timer.StartTrial($"lettermatch-{currentWord}");
    }

    // --- THIS IS THE FULLY CORRECTED FUNCTION ---
    void OnOptionClicked(int buttonIndex) {
        string chosenLetter = optionButtons[buttonIndex].GetComponentInChildren<TextMeshProUGUI>().text;
        bool isCorrect = chosenLetter[0] == correctLetter;
        
        if (isCorrect) {
            // RESTORED: Play sound, increase score, log data, and load next word
            AudioManager.Instance.PlaySFX(AudioManager.Instance.correctSound);
            correctAnswers++;
            timer.SubmitResponse("LetterMatch", "WordCompletion", currentWord, chosenLetter, isCorrect, 0, ""); 
            Invoke(nameof(NextWord), 0.4f);
        } else {
            // Log the specific error for incorrect answers
            AudioManager.Instance.PlaySFX(AudioManager.Instance.wrongSound);
            incorrectAnswers++;
            lives--;
            
            string detail = $"chose:{chosenLetter[0]}-correct:{correctLetter}";
            timer.SubmitResponse("LetterMatch", "WordCompletion", currentWord, chosenLetter, isCorrect, 0, detail);

            UpdateLivesUI();
            if (lives <= 0) {
                EndGame(false);
            }
        }
    }

    void OnSkip() {
        skips++;
        // Make sure to pass an empty string for the error detail on skips
        timer.SubmitResponse("LetterMatch", "WordCompletion", currentWord, "skipped", false, 1, "");
        Invoke(nameof(NextWord), 0.2f);
    }

    void UpdateLivesUI() {
        for (int i = 0; i < lifeHearts.Length; i++) {
            lifeHearts[i].enabled = i < lives;
        }
    }

    void EndGame(bool victory) {
        float totalTime = Time.time - sessionStartTime;
        PlayerPrefs.SetInt("LastGameCorrect", correctAnswers);
        PlayerPrefs.SetInt("LastGameIncorrect", incorrectAnswers);
        PlayerPrefs.SetFloat("LastGameTime", totalTime);
        PlayerPrefs.Save();
        GameManager.Instance.LoadScene("Report");
    }

    public void TogglePauseMenu() {
        bool isPaused = !pauseMenuPanel.activeSelf;
        pauseMenuPanel.SetActive(isPaused);
        Time.timeScale = isPaused ? 0f : 1f;
    }

    public void RestartGame() {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }
    
    public void QuitGame()
    {
        Time.timeScale = 1f;
        GameManager.Instance.LoadScene("MainMenu");
    }
}