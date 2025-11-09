using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private GameObject fallingObjectPrefab;
    [SerializeField] private float spawnInterval = 0.8f;
    [SerializeField] private float xRange = 8f;
    [SerializeField] private float minSpeed = 5f;
    [SerializeField] private float maxSpeed = 10f;
    [SerializeField] private float goodChance = 0.4f; // 40% buenos, 60% malos

    private float timer;

    private void Update()
    {
        if (GameManager.I.IsGameOver) return;

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnOne();
        }
    }

    private void SpawnOne()
    {
        float x = Random.Range(-xRange, xRange);
        var pos = new Vector3(x, transform.position.y, 0f);
        var go = Instantiate(fallingObjectPrefab, pos, Quaternion.identity);

        var fo = go.GetComponent<FallingObject>();
        fo.fallSpeed = Random.Range(minSpeed, maxSpeed);
        fo.isGood = Random.value < goodChance;
    }
}
