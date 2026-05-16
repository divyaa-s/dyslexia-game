// Assets/Scripts/DataManager.cs
using UnityEngine;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System;

public class DataManager : MonoBehaviour {
    public static DataManager Instance;
    private List<TrialData> trials = new List<TrialData>();
    
    // This lets the ReportController access the current session's data
    public List<TrialData> CurrentSessionTrials => trials;
    
    void Awake(){
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void AddTrial(TrialData t) {
        trials.Add(t);
        // This log is helpful for debugging during gameplay
        // Debug.Log($"Added trial {t.trial_id} scene:{t.scene} rt:{t.reaction_time}");
    }

    public void SaveToCSV() {
        if (trials.Count == 0) {
            Debug.LogWarning("No new trials to save.");
            return;
        }

        string path = Path.Combine(Application.persistentDataPath, "playdx_data.csv");
        bool fileExists = File.Exists(path);
        
        try {
            using (var sw = new StreamWriter(path, true, Encoding.UTF8)) {
                if (!fileExists) {
                    sw.WriteLine("user_id,session_id,trial_id,scene,task_type,stimulus,response,correct,reaction_time,skips,error_detail,timestamp");
                }
                foreach (var tr in trials) {
                    string line = $"{tr.user_id},{tr.session_id},{tr.trial_id},{tr.scene},{tr.task_type},{tr.stimulus},{tr.response},{tr.correct},{tr.reaction_time},{tr.skips},{tr.error_detail},{tr.timestamp}";
                    sw.WriteLine(line);
                }
            }

            // THIS IS THE IMPORTANT LINE THAT PRINTS THE PATH
            Debug.Log($"Saved {trials.Count} trials to {path}");
            
            // Clear the list after saving to avoid saving duplicate data next time
            trials.Clear();

        } catch (Exception e) {
            Debug.LogError($"Failed to save CSV file: {e.Message}");
        }
    }
}