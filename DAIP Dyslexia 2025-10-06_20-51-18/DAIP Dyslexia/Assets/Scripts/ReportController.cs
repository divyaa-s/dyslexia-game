// Assets/Scripts/ReportController.cs
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.Networking;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using XCharts.Runtime;

public class ReportController : MonoBehaviour {
    [Header("UI Text Fields")]
    public TextMeshProUGUI mainReportText;
    public TextMeshProUGUI sessionStatsText;
    public TextMeshProUGUI analysisResultText;
    public TextMeshProUGUI analyzePromptText;

    [Header("Buttons")]
    public Button analyzeButton;

    [Header("Chart UI")]
    public PieChart accuracyPieChart;
    public TextMeshProUGUI timeChartLabel;

    [Header("Chart Panel")]
    public GameObject chartPanel;
    public Button showChartsButton;

    void Start() {
        int correct = PlayerPrefs.GetInt("LastGameCorrect", 0);
        int incorrect = PlayerPrefs.GetInt("LastGameIncorrect", 0);
        float time = PlayerPrefs.GetFloat("LastGameTime", 0f);
        string timeString = $"{(int)time / 60:00}:{(int)time % 60:00}";

        mainReportText.text = $"Correct Answers: {correct}\n" +
                              $"Incorrect Attempts: {incorrect}\n" +
                              $"Total Time: {timeString}";

        if (analyzePromptText != null) {
            analyzePromptText.text = "Click 'Analyze Session' for more details.";
            analyzePromptText.gameObject.SetActive(true);
        }

        if(chartPanel != null) chartPanel.SetActive(false);
        if(showChartsButton != null) showChartsButton.interactable = false;
        
        sessionStatsText.gameObject.SetActive(false);
        analysisResultText.gameObject.SetActive(false);
    }

    public void OnAnalyzeSession() {
        if(analyzeButton != null) analyzeButton.interactable = false;
        if (analyzePromptText != null) analyzePromptText.gameObject.SetActive(false);
        
        List<TrialData> trials = DataManager.Instance.CurrentSessionTrials;
        if (trials == null || trials.Count == 0) {
            analysisResultText.text = "No trial data to analyze.";
            analysisResultText.gameObject.SetActive(true);
            return;
        }

        var payload = new FeaturePayload();
        payload.accuracy = (float)trials.Count(t => t.correct) / trials.Count;
        var reactionTimes = trials.Select(t => t.reaction_time).ToList();
        payload.avg_reaction_time = reactionTimes.Average();
        float sumOfSquares = reactionTimes.Select(rt => (rt - payload.avg_reaction_time) * (rt - payload.avg_reaction_time)).Sum();
        payload.std_reaction_time = Mathf.Sqrt(sumOfSquares / trials.Count);
        payload.skip_count = trials.Count(t => t.response == "skipped");
        var unscrambleTrials = trials.Where(t => t.scene == "WordUnscramble").ToList();
        payload.avg_unscramble_error = unscrambleTrials.Count > 0 ? (float)unscrambleTrials.Average(t => t.skips) / 100.0f : 0;
        
        var title = accuracyPieChart.EnsureChartComponent<Title>();
        title.text = $"Accuracy ({payload.accuracy:P0})";

        var series = accuracyPieChart.GetSerie("Series 1");
        if (series != null)
        {
            // --- FIX: The class name is SerieData (singular) ---
            SerieData dataSlice1 = series.data[0]; 
            if (dataSlice1 != null)
            {
                dataSlice1.name = "Correct";
                dataSlice1.data[1] = payload.accuracy;
            }

            // --- FIX: The class name is SerieData (singular) ---
            SerieData dataSlice2 = series.data[1]; 
            if (dataSlice2 != null)
            {
                dataSlice2.name = "Incorrect";
                dataSlice2.data[1] = (1.0f - payload.accuracy);
            }

            accuracyPieChart.RefreshChart();
        }
        
        timeChartLabel.text = $"Avg. Response Time ({payload.avg_reaction_time:F2}s)";
        sessionStatsText.gameObject.SetActive(false);
        
        StartCoroutine(GetPrediction(payload));
    }

    IEnumerator GetPrediction(FeaturePayload payload) {
        analysisResultText.text = "Analyzing session...";
        analysisResultText.gameObject.SetActive(true);

        string jsonPayload = JsonUtility.ToJson(payload);
        string url = "http://127.0.0.1:5000/predict";

        using (UnityWebRequest request = new UnityWebRequest(url, "POST")) {
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonPayload);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success) {
                analysisResultText.text = "Error: Could not connect to analysis server.";
            } else {
                string jsonResponse = request.downloadHandler.text;
                PredictionResponse response = JsonUtility.FromJson<PredictionResponse>(jsonResponse);
                
                string explanation = "";
                Color riskColor = Color.white;

                switch (response.risk_level) {
                    case "Low Risk":    explanation = "Gameplay patterns appear to be within the typical range. Great job!"; riskColor = Color.green; break;
                    case "Moderate Risk": explanation = "Some gameplay patterns were slightly unusual. This is common and may not indicate an issue."; riskColor = new Color(1.0f, 0.64f, 0.0f); break;
                    case "High Risk":   explanation = "Several gameplay patterns were anomalous. If this happens consistently, speaking with an educational specialist may be helpful."; riskColor = Color.red; break;
                }

                var theme = accuracyPieChart.theme;
                theme.colorPalette.Clear();
                theme.colorPalette.Add(riskColor);
                theme.colorPalette.Add(Color.grey);
                accuracyPieChart.RefreshChart();
                
                analysisResultText.text = $"<color=#{ColorUtility.ToHtmlStringRGB(riskColor)}>Risk Level: {response.risk_level}</color>\n" +
                                          $"<size=80%>{explanation}</size>";
                
                if(showChartsButton != null) showChartsButton.interactable = true;
            }
        }
    }

    public void ShowCharts() {
        if(chartPanel != null) chartPanel.SetActive(true);
    }
    
    public void HideCharts() {
        if(chartPanel != null) chartPanel.SetActive(false);
    }
    
    public void OnSave() {
        DataManager.Instance.SaveToCSV();
    }
    
    public void GoToMainMenu(){
        GameManager.Instance.LoadScene("MainMenu");
    }
}