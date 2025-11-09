using UnityEngine;
using TMPro;

public class ScoreHUD : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    private void Update()
    {
        if (GameManager.I == null) return;
        scoreText.text = $"Puntaje: {GameManager.I.CurrentScore}";
    }
}
