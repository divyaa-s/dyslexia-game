using System;

[Serializable]
public class TrialData {
    public string user_id;
    public string session_id;
    public string trial_id;
    public string scene;
    public string task_type;
    public string stimulus;
    public string response;
    public bool correct;
    public string error_detail; // <-- ADD THIS LINE
    public float reaction_time;
    public int skips;
    public string timestamp; // ISO 8601
}
