// Assets/Scripts/ApiHelper.cs
using System;

[Serializable]
public class FeaturePayload {
    public float avg_reaction_time;
    public float std_reaction_time;
    public float accuracy;
    public float skip_count;
    public float avg_unscramble_error;
}

[Serializable]
public class PredictionResponse {
    public string risk_level;
    public float anomaly_score;
}