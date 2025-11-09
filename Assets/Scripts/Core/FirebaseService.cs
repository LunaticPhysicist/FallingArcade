using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Firebase.Firestore;
using UnityEngine;

public class FirebaseService : MonoBehaviour
{
    public static FirebaseService I { get; private set; }
    private FirebaseFirestore db;

    [SerializeField] private string highscoresCollection = "Highscores";
    [SerializeField] private string sessionsCollection = "Sessions";

    private void Awake()
    {
        if (I != null) { Destroy(gameObject); return; }
        I = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        if (FirebaseInitializer.IsReady)
            db = FirebaseFirestore.DefaultInstance;
    }

    private void EnsureDb()
    {
        if (db == null) db = FirebaseFirestore.DefaultInstance;
    }

    public async Task<bool> SaveHighscoreAsync(string playerName, int score)
    {
        try
        {
            EnsureDb();
            var doc = new Dictionary<string, object>{
                { "playerName", string.IsNullOrWhiteSpace(playerName) ? "Player" : playerName },
                { "score", score },
                { "timestamp", FieldValue.ServerTimestamp }

            };
            await db.Collection(highscoresCollection).AddAsync(doc);
            return true;
        }
        catch (Exception e)
        {
            Debug.LogError($"[FS] SaveHighscore failed: {e.Message}");
            return false;
        }
    }

    public async Task<List<(string name, int score)>> GetTopHighscoresAsync(int limit = 10)
    {
        var list = new List<(string, int)>();
        try
        {
            EnsureDb();
            var snap = await db.Collection(highscoresCollection)
                               .OrderByDescending("score")
                               .Limit(limit)
                               .GetSnapshotAsync();
            foreach (var d in snap.Documents)
            {
                string n = d.TryGetValue("playerName", out string _n) ? _n : "Player";
                int s = d.TryGetValue("score", out long _s) ? (int)_s : 0;
                list.Add((n, s));
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"[FS] GetTopHighscores failed: {e.Message}");
        }
        return list;
    }

    public async Task<bool> SaveSessionAnalyticsAsync(SessionAnalytics sa)
    {
        try
        {
            EnsureDb();
            var doc = new Dictionary<string, object>{
                { "playerName", sa.PlayerName },
                { "attemptNumber", sa.AttemptNumber },
                { "objectsCaught", sa.ObjectsCaught },
                { "objectsDodged", sa.ObjectsDodged },
                { "totalPlaySeconds", sa.TotalPlaySeconds },
                { "sessionStart", sa.SessionStart },
                { "sessionEnd", sa.SessionEnd },
                { "device", SystemInfo.deviceModel },
                { "platform", Application.platform.ToString() }
            };
            await db.Collection(sessionsCollection).AddAsync(doc);
            return true;
        }
        catch (Exception e)
        {
            Debug.LogError($"[FS] SaveSessionAnalytics failed: {e.Message}");
            return false;
        }
    }
}

[Serializable]
public class SessionAnalytics
{
    public string PlayerName;
    public int AttemptNumber;
    public int ObjectsCaught;
    public int ObjectsDodged;
    public float TotalPlaySeconds;
    public DateTime SessionStart;
    public DateTime SessionEnd;
}
