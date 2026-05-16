# process_data.py
import pandas as pd

def create_features(df):
    print("Reading playdx_data.csv...")
    # Group data by each unique session
    sessions = df.groupby('session_id')
    
    feature_list = []
    
    for session_id, session_df in sessions:
        print(f"Processing session: {session_id}...")
        
        # Basic features
        avg_rt = session_df['reaction_time'].mean()
        std_rt = session_df['reaction_time'].std()
        accuracy = session_df['correct'].mean()
        total_trials = len(session_df)
        
        # Game-specific features
        unscramble_trials = session_df[session_df['scene'] == 'WordUnscramble']
        # We stored seqError * 100 in the 'skips' column
        avg_unscramble_error = unscramble_trials['skips'].mean() / 100.0 if not unscramble_trials.empty else 0
        
        # Count actual skips (where response is 'skipped')
        skip_count = len(session_df[session_df['response'] == 'skipped'])

        feature_list.append({
            'session_id': session_id,
            'avg_reaction_time': avg_rt,
            'std_reaction_time': std_rt,
            'accuracy': accuracy,
            'total_trials': total_trials,
            'skip_count': skip_count,
            'avg_unscramble_error': avg_unscramble_error
        })
        
    return pd.DataFrame(feature_list)

if __name__ == "__main__":
    try:
        # Load the raw data
        data = pd.read_csv('playdx_data.csv')
        
        # Create session features
        features_df = create_features(data)
        
        # Save to a new CSV file
        features_df.to_csv('session_features.csv', index=False)
        
        print("\nSuccessfully created session_features.csv with the following data:")
        print(features_df)
        
    except FileNotFoundError:
        print("Error: playdx_data.csv not found. Make sure it's in the same folder as this script.")