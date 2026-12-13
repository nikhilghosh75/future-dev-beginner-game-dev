using System.Collections.Generic;
using UnityEngine;

// The class that spawns enemies
// Currently, it spawns enemies every 1 second, and doesn't increase over time
public class EnemySpawner : MonoBehaviour
{
    // These two variables describe the points that the enemies should spawn
    public float xPoint;
    public List<float> yPoints;

    // The enemy prefab to spawn. A prefab and a in-scene GameObject shared the same type
    public GameObject enemyPrefab;

    public float timeBetweenSpawn;

    float timeUntilSpawn = 0;

    // Update is called once per frame
    void Update()
    {
        // This spawns an enemy once every timeBetweenSpawn seconds
        timeUntilSpawn -= Time.deltaTime;
        if (timeUntilSpawn < 0)
        {
            // Pick a random row using Random.Range
            int row = Random.Range(0, yPoints.Count);

            // Spawn the enemy at the position
            Vector2 spawnPosition = new Vector2(xPoint, yPoints[row]);
            Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
            timeUntilSpawn = timeBetweenSpawn;
        }
    }
}
