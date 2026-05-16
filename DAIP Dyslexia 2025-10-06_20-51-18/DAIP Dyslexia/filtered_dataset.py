import pandas as pd

# Load the dataset
try:
    df = pd.read_csv('dict_1.csv')
except FileNotFoundError:
    print("Error: The file 'archive/en_dictionary.csv' was not found.")
    print("Please make sure the CSV file is in a folder named 'archive' in the same directory as the script.")
    exit()

# Filter for 3 and 4-letter words
filtered_df = df[df['word'].str.len().isin([3, 4])]

# --- For the "easy to spell" part ---
# "Easy to spell" is subjective, but here are some ideas you can add to the script.
# This part is commented out, but you can uncomment and modify it to your needs.

# Example 1: Remove words with specific letters (e.g., 'q', 'x', 'z')
# difficult_letters = ['q', 'x', 'z']
# easy_words_df = filtered_df[~filtered_df['word'].str.contains('|'.join(difficult_letters))]

# Example 2: Keep only words from a pre-defined list of easy words.
# easy_word_list = ['cat', 'dog', 'run', 'eat', 'play', 'ball', 'jump'] # Add more words to this list
# easy_words_df = filtered_df[filtered_df['word'].isin(easy_word_list)]

# For now, we will just use the length-filtered list.
# You can manually review "filtered_words.csv" and create your own list of easy words.
easy_words_df = filtered_df

# Save the filtered words to a new CSV file
easy_words_df.to_csv('newdict.csv', index=False)

print("Filtered 3 and 4-letter words have been saved to 'filtered_words.csv'")
print(f"Total words found: {len(easy_words_df)}")