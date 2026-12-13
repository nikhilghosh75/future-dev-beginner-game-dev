using UnityEngine;

// A class that moves the enemy when it can move, when it is blocked by a tower, it eats the tower instead
public class EnemyMovement : MonoBehaviour
{
    // The speed that the enemy moves at. Was in the original
    public float speed;

    public LayerMask towerMask;
    public int damagePerSecond;

    Health currentEnemyHealth = null;
    float timeSinceLastEat = 0f;

    // Update is called once per frame
    void Update()
    {
        // If we have a tower to eat, we don't move and instead eat on the timer
        if (currentEnemyHealth != null)
        {
            // This Update piece of code calls currentEnemyHealth.Damage every second
            timeSinceLastEat += Time.deltaTime;
            if (timeSinceLastEat >= 1)
            {
                currentEnemyHealth.Damage(damagePerSecond);
                timeSinceLastEat = 0;
            }
        }
        else
        {
            // If we don't have a tower to eat, then we just move to the left
            transform.Translate(new Vector3(-speed * Time.deltaTime, 0, 0));
        }
    }

    // https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/monobehaviour/ontriggerenter2d
    void OnTriggerEnter2D(Collider2D other)
    {
        if (currentEnemyHealth != null) return;

        // Line 42 is how the we use towerMask to detect whether gameObject is in the layerMask
        if ((towerMask.value & (1 << other.gameObject.layer)) != 0)
        {
            // currentEnemyHealth stores the current tower we are damaging
            currentEnemyHealth = other.GetComponent<Health>();
        }
    }

    // https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/monobehaviour/ontriggerexit2d
    void OnTriggerExit2D(Collider2D other)
    {
        if (currentEnemyHealth != null) return;

        if (currentEnemyHealth.gameObject == other.gameObject)
        {
            // If we have exited our currentEnemyHealth (likely because it was destroyed), set our current tower to null
            currentEnemyHealth = null;
        }
    }
}
