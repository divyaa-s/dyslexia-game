// Assets/Scripts/HistoryController.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.IO;
using System.Linq;

// A class to hold the summarized data for one session
public class SessionSummary
{
    public string SessionId;
    public string SessionDate;
    public float Accuracy;
    public float AvgReactionTime;
    public Dictionary<string, int> ErrorCounts = new Dictionary<string, int>();
}

public class HistoryController : MonoBehaviour
{
    public GameObject historyItemPrefab; // Drag your prefab here
    public Transform contentPanel;       // The 'Content' object of the ScrollView
    public Button backButton;

    void Start()
    {
        backButton.onClick.AddListener(() => GameManager.Instance.LoadScene("MainMenu"));
        LoadAndDisplayHistory();
    }

    void LoadAndDisplayHistory()
    {
        string path = Path.Combine(Application.persistentDataPath, "playdx_data.csv");
        if (!File.Exists(path))
        {
            // Display a message if no history exists
            CreateHistoryItem("No history data found. Play a game to create a report!");
            return;
        }

        // Read all lines from the CSV
        var allLines = File.ReadAllLines(path).ToList();
        if (allLines.Count <= 1) return; // Only header exists

        // Group lines by session_id (the second column, index 1)
        var sessions = allLines.Skip(1) // Skip header
                              .Select(line => line.Split(','))
                              .GroupBy(parts => parts[1]);

        foreach (var session in sessions)
        {
            var sessionTrials = session.ToList();
            var summary = new SessionSummary();
            summary.SessionId = session.Key;
            
            // Extract date from the first trial of the session
            summary.SessionDate = sessionTrials[0][10].Split(' ')[0];

            // Calculate stats
            summary.Accuracy = (float)sessionTrials.Count(t => bool.Parse(t[7])) / sessionTrials.Count;
            summary.AvgReactionTime = sessionTrials.Average(t => float.Parse(t[8]));

            // Tally specific errors
            var errors = sessionTrials.Where(t => !string.IsNullOrEmpty(t[9]));
            foreach (var error in errors)
            {
                string detail = error[9];
                if (summary.ErrorCounts.ContainsKey(detail))
                    summary.ErrorCounts[detail]++;
                else
                    summary.ErrorCounts[detail] = 1;
            }

            // Create a UI element for this session's summary
            string displayText = $"<b>Session Date:</b> {summary.SessionDate}\n" +
                                 $"<b>Accuracy:</b> {summary.Accuracy:P0}\n" +
                                 $"<b>Avg. Response Time:</b> {summary.AvgReactionTime:F2}s";
            
            if (summary.ErrorCounts.Any())
            {
                displayText += "\n<b>Common Confusions:</b>";
                foreach (var errorPair in summary.ErrorCounts)
                {
                    displayText += $"\n- {errorPair.Key} ({errorPair.Value} times)";
                }
            }
            CreateHistoryItem(displayText);
        }
    }

    void CreateHistoryItem(string text)
    {
        GameObject newItem = Instantiate(historyItemPrefab, contentPanel);
        newItem.GetComponentInChildren<TextMeshProUGUI>().text = text;
        newItem.SetActive(true);
    }
}