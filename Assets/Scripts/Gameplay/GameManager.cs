using UnityEngine;
using UnityEngine.SceneManagement;
using System;

public class GameManager : MonoBehaviour
{
    public static GameManager I { get; private set; }

    public string PlayerName;
    public int CurrentScore;
    public bool IsGameOver;

    public int AttemptNumber;
    public int ObjectsCaught;
    public int ObjectsDodged;
    private DateTime sessionStart;

    private void Awake()
    {
        if (I != null) { Destroy(gameObject); return; }
        I = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start() { ResetRun(); }

    public void ResetRun()
    {
        IsGameOver = false; CurrentScore = 0; ObjectsCaught = 0; ObjectsDodged = 0;
        sessionStart = DateTime.UtcNow; AttemptNumber++;
        AnalyticsLogger.I?.LogEventSimple("session_start");
    }

    public void AddScore(int amount) { if (!IsGameOver) CurrentScore += amount; }
    public void OnCaught() { ObjectsCaught++; AddScore(5); }
    public void OnDodged() { ObjectsDodged++; AddScore(1); }

    public async void EndGame()
    {
        if (IsGameOver) return; IsGameOver = true;
        var end = DateTime.UtcNow; var secs = (float)(end - sessionStart).TotalSeconds;

        if (!string.IsNullOrEmpty(PlayerName))
            await FirebaseService.I.SaveHighscoreAsync(PlayerName, CurrentScore);

        var sa = new SessionAnalytics
        {
            PlayerName = PlayerName,
            AttemptNumber = AttemptNumber,
            ObjectsCaught = ObjectsCaught,
            ObjectsDodged = ObjectsDodged,
            TotalPlaySeconds = secs,
            SessionStart = sessionStart,
            SessionEnd = end
        };
        await FirebaseService.I.SaveSessionAnalyticsAsync(sa);

        SceneManager.LoadScene("Results");
    }

    public void SetPlayerName(string name) => PlayerName = name;
}
