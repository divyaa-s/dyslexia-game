// Assets/Scripts/GameManager.cs
using UnityEngine;
using UnityEngine.SceneManagement;
using System;

public class GameManager : MonoBehaviour {
    public static GameManager Instance;
    public static int SelectedWordLength; // <-- ADD THIS LINE

    void Awake(){
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (!PlayerPrefs.HasKey("playdx_user_id")){
            PlayerPrefs.SetString("playdx_user_id", Guid.NewGuid().ToString());
            PlayerPrefs.Save();
        }
        StartNewSession();
    }

    public void StartNewSession(){
        string sessionId = "session-" + Guid.NewGuid().ToString();
        PlayerPrefs.SetString("playdx_session_id", sessionId);
        PlayerPrefs.Save();
        Debug.Log("New session: " + sessionId);
    }

    public void LoadScene(string sceneName){
        SceneManager.LoadScene(sceneName);
    }
}