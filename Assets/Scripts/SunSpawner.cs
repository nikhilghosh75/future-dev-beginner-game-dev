using UnityEngine;

// Spawns Suns once every timeBetweenSpawns seconds to enable the player to get currency
// We assume that the SunSpawner is on the same GameObject as the Grid component
public class SunSpawner : MonoBehaviour
{
    // The prefab that we spawn
    public GameObject sunPrefab;

    Grid grid;
    public float timeBetweenSpawns;

    float timeUntilSpawn = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        grid = GetComponent<Grid>();
    }

    // Update is called once per frame
    void Update()
    {
        // Every timeBetweenSpawn seconds, we spawn a sun at a random spot on the grid
        timeUntilSpawn -= Time.deltaTime;

        if (timeUntilSpawn <= 0f)
        {
            int x = Random.Range(0, grid.columns);
            int y = Random.Range(0, grid.rows);

            Tile tile = grid.GetTileAtPosition(x, y);
            Instantiate(sunPrefab, tile.transform.position, Quaternion.identity);
            timeUntilSpawn = timeBetweenSpawns;
        }
    }
}
