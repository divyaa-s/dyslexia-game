// Assets/Scripts/ReactionTimer.cs
using UnityEngine;
using System;

public class ReactionTimer : MonoBehaviour {
    private float startTime;
    private string currentTrialId;

    void Awake() {
        DontDestroyOnLoad(gameObject);
    }

    public void StartTrial(string trialId) {
        currentTrialId = trialId;
        startTime = Time.realtimeSinceStartup;
    }

    public void SubmitResponse(string sceneName, string taskType, string stimulus, string response, bool correct, int skips = 0, string errorDetail = "") {
        float rt = Time.realtimeSinceStartup - startTime;
        var tr = new TrialData {
            user_id = PlayerPrefs.GetString("playdx_user_id", "unknown"),
            session_id = PlayerPrefs.GetString("playdx_session_id", "session-0"),
            trial_id = currentTrialId ?? ("t-" + Guid.NewGuid().ToString()),
            scene = sceneName,
            task_type = taskType,
            stimulus = stimulus,
            response = response,
            correct = correct,
            reaction_time = rt,
            skips = skips,
            error_detail = errorDetail, // <-- ADD THIS LINE
            timestamp = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")

        };
        DataManager.Instance.AddTrial(tr);
    }
}
