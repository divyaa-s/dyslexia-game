# Dyslexia Game - Screening & Educational Tool

An interactive Unity-based game designed to help in the early screening and cognitive support for individuals with dyslexia. The project combines gamified learning with data-driven performance tracking to assess reaction times and accuracy in word-based tasks.

## 🚀 Overview

This project was developed as a tool to engage users in literacy-based challenges while silently collecting data on their cognitive processing patterns. By analyzing reaction times and error types (e.g., letter reversals or phonetic substitutions), the application provides insights into potential dyslexic traits.

## ✨ Key Features

- **Letter Match Mode**: A "fill-in-the-blank" style challenge where users identify the missing letter in a word.
- **Word Unscramble**: Encourages spatial and phonological awareness by asking users to reorder jumbled letters.
- **Real-time Performance Analytics**: 
  - **Reaction Timer**: Tracks precise response times for every trial.
  - **Error Categorization**: Logs specific mistakes (e.g., choosing 'd' instead of 'b').
- **Dynamic Vocabulary**: Integrates a custom dictionary system (CSV-based) that can be filtered and updated via Python scripts.
- **Progress Reporting**: Generates a detailed end-of-session report showing accuracy, speed, and trial history.
- **Premium UI/UX**: Built using Unity's Universal Render Pipeline (URP) with a clean, kid-friendly interface and immersive audio feedback.

## 🛠️ Technology Stack

- **Game Engine**: Unity 2022+
- **Graphics Pipeline**: Universal Render Pipeline (URP)
- **Programming Language**: C# (Unity), Python (Data Processing)
- **UI System**: TextMesh Pro, Unity UI
- **Data Storage**: CSV, PlayerPrefs
- **Libraries**: Pandas (Python) for dataset filtering

## 📁 Project Structure

```text
DAIP Dyslexia/
├── Assets/
│   ├── Scripts/            # Core game logic (GameManager, LetterMatch, ReportController)
│   ├── Scenes/             # MainMenu, Game levels, Report Scene
│   ├── Resources/          # Audio clips and Vocabulary datasets
│   └── Prefabs/            # Reusable UI elements and game objects
├── python/                 # Python scripts for dictionary processing
│   └── filtered_dataset.py # Script to filter 3-4 letter words from master datasets
├── ProjectSettings/        # Unity project configurations
└── dict.csv                # Main word database
```

## ⚙️ Setup & Installation

### Prerequisites
- **Unity Hub** & **Unity Editor** (2022.3 LTS recommended)
- **Python 3.x** (for data processing scripts)

### Installation Steps
1. **Clone the Repository**:
   ```bash
   git clone https://github.com/your-username/dyslexia-game.git
   cd dyslexia-game
   ```

2. **Open in Unity**:
   - Open Unity Hub.
   - Click `Add` and select the `DAIP Dyslexia` folder.
   - Wait for Unity to import assets and resolve dependencies.

3. **Data Preprocessing (Optional)**:
   If you want to update the word list:
   ```bash
   pip install pandas
   python filtered_dataset.py
   ```

4. **Run the Game**:
   - Open `Assets/Scenes/MainMenu.unity`.
   - Press the **Play** button in the Unity Editor.

## 📊 Analytics & Reporting

The game tracks performance using the `TrialData` structure, logging:
- **Trial ID**: Unique identifier for each question.
- **Success/Failure**: Binary result of the user's attempt.
- **Response Time**: Measured in milliseconds.
- **Error Detail**: Specific letters swapped or skipped.

This data is stored locally and visualized in the **Report Scene** at the end of every session, allowing educators or parents to review progress.

## 🤝 Contributing

Contributions are welcome! If you'd like to improve the word lists, UI, or analytics engine:
1. Fork the project.
2. Create your Feature Branch (`git checkout -b feature/AmazingFeature`).
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`).
4. Push to the branch (`git push origin feature/AmazingFeature`).
5. Open a Pull Request.

## 📄 License

Distributed under the MIT License. See `LICENSE` for more information.

---
*Developed for research and educational purposes in dyslexia screening.*
