# train_model.py
import pandas as pd
from sklearn.ensemble import IsolationForest
import joblib

print("Starting model training...")

# Load the features we created in step 1
features_df = pd.read_csv('session_features.csv')

# These are the columns the model will learn from
feature_columns = [
    'avg_reaction_time', 
    'std_reaction_time', 
    'accuracy', 
    'skip_count', 
    'avg_unscramble_error'
]

X = features_df[feature_columns]

print("Training data features:")
print(X)

# Initialize the Isolation Forest model
# `contamination` is the expected proportion of anomalies in the data. 
# 'auto' is a good default.
model = IsolationForest(contamination='auto', random_state=42)

# Train the model
model.fit(X)

# Save the trained model to a file
joblib.dump(model, 'iso_forest_model.pkl')

print("\nModel training complete!")
print("Trained model saved to iso_forest_model.pkl")