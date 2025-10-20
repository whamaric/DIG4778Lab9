using UnityEngine;

public class TargetSpawnManager : MonoBehaviour
{
    public TargetSpawner targetSpawner;
    public float minSpawnInterval = 1f;
    public float maxSpawnInterval = 2.5f;

    private float timer;

    void Start()
    {
        timer = Random.Range(minSpawnInterval, maxSpawnInterval);
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            SpawnRandomTarget();
            timer = Random.Range(minSpawnInterval, maxSpawnInterval);
        }
    }

    void SpawnRandomTarget()
    {
        // Randomly choose which target to spawn
        int targetType = Random.Range(0, 2); // 0 or 1, adjust if you add more types

        switch (targetType)
        {
            case 0:
                targetSpawner.SpawnFastTarget();
                break;
            case 1:
                targetSpawner.SpawnLargeTarget();
                break;
            // Add more cases if you add more target types
        }
    }
}
