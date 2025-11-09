using UnityEngine;

public class ScoreTicker : MonoBehaviour
{
    [SerializeField] private int pointsPerSecond = 5;
    private void Update()
    {
        if (GameManager.I == null || GameManager.I.IsGameOver) return;
        GameManager.I.AddScore(Mathf.RoundToInt(pointsPerSecond * Time.deltaTime));
    }
}
