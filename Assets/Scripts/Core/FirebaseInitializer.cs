using UnityEngine;
using Firebase;
using System.Threading.Tasks;

public class FirebaseInitializer : MonoBehaviour
{
    public static bool IsReady { get; private set; }

    private async void Awake()
    {
        DontDestroyOnLoad(gameObject);
        var status = await FirebaseApp.CheckAndFixDependenciesAsync();
        IsReady = (status == DependencyStatus.Available);
        if (!IsReady) Debug.LogError($"[Firebase] Dependencies NOT available: {status}");
        else Debug.Log("[Firebase] Dependencies OK");
    }
}
