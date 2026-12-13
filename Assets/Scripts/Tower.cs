using UnityEngine;

// The tower that shoots out bullets (by spawning them as prefabs) only when there are enemies in range
public class Tower : MonoBehaviour
{
    public GameObject bulletPrefab;

    public float timeBetweenSpawns;

    public float range;

    public LayerMask enemyLayer;

    float timeUntilSpawn;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // This checks the raycast every timeUntilSpawn time
        timeUntilSpawn -= Time.deltaTime;
        if (timeUntilSpawn < 0)
        {
            // Raycasts ask the wuestion "are there any enemies on this line". It defines the line by the start, direction, and length
            // https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/physics2d/raycast
            RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.right, range, enemyLayer.value);
            if (hit)
            {
                // If we hit something, we spawn a bullet
                Instantiate(bulletPrefab, transform.position, Quaternion.identity);
                timeUntilSpawn = timeBetweenSpawns;
            }
        }
    }
}
