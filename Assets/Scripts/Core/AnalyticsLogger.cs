using UnityEngine;
#if UNITY_ANDROID || UNITY_IOS
using Firebase.Analytics;
#endif

public class AnalyticsLogger : MonoBehaviour
{
    public static AnalyticsLogger I { get; private set; }

    private void Awake()
    {
        if (I != null) { Destroy(gameObject); return; }
        I = this;
        DontDestroyOnLoad(gameObject);
    }

    public void LogEventSimple(string name)
    {
#if UNITY_ANDROID || UNITY_IOS
        FirebaseAnalytics.LogEvent(name);
#else
        Debug.Log($"[Analytics-Editor] {name}");
#endif
    }
}
