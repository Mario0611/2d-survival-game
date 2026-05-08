using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private float spawnInterval = 10f; // seconden tussen spawns

    private float timer;

    void Start()
    {
        // Lees gekozen interval uit DifficultySelection
        spawnInterval = PlayerPrefs.GetFloat("spawnInterval", spawnInterval);
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            timer = 0f; // reset de timer

            int rand = Random.Range(0, spawnPoints.Length);
            Instantiate(enemyPrefab,
                        spawnPoints[rand].position,
                        spawnPoints[rand].rotation);
        }
    }
}
