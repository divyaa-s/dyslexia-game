// Assets/Scripts/WordUnscrambleController.cs
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;

public class WordUnscrambleController : MonoBehaviour {
    [Header("UI Elements")]
    public TextMeshProUGUI scrambledText;
    public TMP_InputField answerInput;
    public Button submitButton;
    public Image[] lifeHearts;
    public Button skipButton;

    [Header("Game Data")]
    public TextAsset vocabularyFile;

    [Header("Pause Menu UI")]
    public GameObject pauseMenuPanel;

    private string targetWord;
    private ReactionTimer timer;
    private int lives = 3;
    private int correctAnswers = 0;
    private int incorrectAnswers = 0;
    private int skips = 0;
    private float sessionStartTime;
    private List<string> remainingWords;
    private HashSet<string> validWords;

    void Start() {
        timer = FindAnyObjectByType<ReactionTimer>();
        sessionStartTime = Time.time;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayMusic(AudioManager.Instance.gameTheme);
        }

        if (vocabularyFile != null)
        {
            string[] allWords = vocabularyFile.text.Split(new[] { "\r\n", "\r", "\n" }, System.StringSplitOptions.RemoveEmptyEntries);
            validWords = new HashSet<string>(allWords.Select(w => w.Trim().ToUpper()));
            remainingWords = allWords.Where(word => word.Trim().Length == GameManager.SelectedWordLength).ToList();

            if (remainingWords.Count == 0)
            {
                Debug.LogWarning($"No words of length {GameManager.SelectedWordLength} found in vocabulary file!");
            }
        }
        else
        {
            Debug.LogError("Vocabulary file not assigned in the Inspector!");
            validWords = new HashSet<string>();
            remainingWords = new List<string>();
        }
        
        submitButton.onClick.RemoveAllListeners();
        submitButton.onClick.AddListener(OnSubmit);
        answerInput.onSubmit.AddListener((s) => OnSubmit());

        if (skipButton != null) {
            skipButton.onClick.RemoveAllListeners();
            skipButton.onClick.AddListener(OnSkip);
        }

        NextTrial();
    }
    
    // --- THIS IS THE CORRECT, MERGED FUNCTION ---
    void OnSubmit() {
        string ans = answerInput.text.Trim().ToUpper();
        if (string.IsNullOrEmpty(ans)) return;

        bool isAWord = validWords.Contains(ans);
        bool isAnagram = CheckAnagram(ans, targetWord);
        bool correct = isAWord && isAnagram;

        timer.SubmitResponse("WordUnscramble", "WordUnscramble", targetWord, ans, correct, 0,"");

        if (correct) {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.correctSound); // Play correct sound
            correctAnswers++;
            Invoke(nameof(NextTrial), 0.4f);
        } else {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.wrongSound); // Play wrong sound
            incorrectAnswers++;
            lives--;
            UpdateLivesUI();
            if (lives <= 0) {
                EndGame(false);
            } else {
                answerInput.text = "";
                answerInput.ActivateInputField();
            }
        }
    }
    
    private bool CheckAnagram(string word1, string word2) {
        if (word1.Length != word2.Length) {
            return false;
        }
        var s1 = string.Concat(word1.OrderBy(c => c));
        var s2 = string.Concat(word2.OrderBy(c => c));
        return s1 == s2;
    }
    
    void NextTrial() {
        if (remainingWords.Count == 0) {
            EndGame(true);
            return;
        }

        int wordIndex = Random.Range(0, remainingWords.Count);
        targetWord = remainingWords[wordIndex].ToUpper();
        remainingWords.RemoveAt(wordIndex);

        scrambledText.text = Scramble(targetWord);
        answerInput.text = "";
        answerInput.ActivateInputField(); 
        timer.StartTrial($"wordunscramble-{targetWord}");
    }

    string Scramble(string w) {
        char[] arr = w.ToCharArray();
        string scrambled;
        do {
            for (int i = 0; i < arr.Length - 1; i++) {
                int j = Random.Range(i, arr.Length);
                var tmp = arr[i]; arr[i] = arr[j]; arr[j] = tmp;
            }
            scrambled = new string(arr);
        } while (scrambled == w && w.Length > 1);
        
        return scrambled;
    }
    
    void OnSkip() {
        skips++;
        timer.SubmitResponse("WordUnscramble", "WordUnscramble", targetWord, "skipped", false, 1,"");
        Invoke(nameof(NextTrial), 0.2f);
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
        // First, un-pause the game by resetting the time scale
        Time.timeScale = 1f;
        // Now, load the MainMenu scene
        GameManager.Instance.LoadScene("MainMenu");
    }
}