using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Text;
using System.Collections.Generic;

public class ResultsUI : MonoBehaviour
{
    [SerializeField] private TMP_Text yourScoreText;
    [SerializeField] private TMP_Text rankingText;

    private async void OnEnable()
    {
        if (GameManager.I != null)
            yourScoreText.text = $"Tu puntaje: {GameManager.I.CurrentScore}";
        var top = await FirebaseService.I.GetTopHighscoresAsync(10);
        rankingText.text = BuildTable(top);
    }

    private string BuildTable(List<(string name, int score)> top)
    {
        var sb = new StringBuilder();
        sb.AppendLine("TOP 10");
        for (int i = 0; i < top.Count; i++)
        {
            var (n, s) = top[i];
            sb.AppendLine($"{i + 1}. {n} — {s}");
        }
        return sb.ToString();
    }

    // Botones
    public void OnRetry() { GameManager.I?.ResetRun(); SceneManager.LoadScene("Game"); }
    public void OnMenu() { SceneManager.LoadScene("MainMenu"); }
}
