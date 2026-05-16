# app.py
from flask import Flask, request, jsonify
import joblib
import numpy as np

app = Flask(__name__)

# Load our trained model
model = joblib.load('iso_forest_model.pkl')

# Define the names of the features our model expects, in the correct order
feature_names = [
    'avg_reaction_time', 
    'std_reaction_time', 
    'accuracy', 
    'skip_count', 
    'avg_unscramble_error'
]

@app.route('/predict', methods=['POST'])
def predict():
    # Get the JSON data sent from Unity
    data = request.json
    
    # Arrange the features in the correct order
    features = [data[name] for name in feature_names]
    
    # Use the model to get a prediction score
    # The score is a measure of anomaly, lower is more anomalous
    score = model.decision_function(np.array(features).reshape(1, -1))[0]
    
    # Convert the score into a risk level
    risk_level = "Low Risk"
    if score < 0:
      risk_level = "Moderate Risk"
    if score < -0.1:
      risk_level = "High Risk"
      
    print(f"Received features. Score: {score:.4f} -> Risk: {risk_level}")
      
    # Send the result back to Unity
    return jsonify({
        'risk_level': risk_level, 
        'anomaly_score': float(score)
    })

if __name__ == '__main__':
    # Run the server on localhost, port 5000
    print("Starting Flask server... Send POST requests to http://127.0.0.1:5000/predict")
    app.run(host='0.0.0.0', port=5000)