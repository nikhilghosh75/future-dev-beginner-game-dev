using UnityEngine;

// A script that controls the bullet's movement and ability to damage
public class Bullet : MonoBehaviour
{
    public float speed;
    public float timeUntilDestroy;

    public int damage;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Make the OnTimeExpire function scheduled to be called after timeUntilDestroy seconds
        https://learn.unity.com/tutorial/invoke-2d
        Invoke("OnTimeExpire", timeUntilDestroy);
    }

    // Update is called once per frame
    void Update()
    {
        // Constantly move the bullet to the right every frame,
        transform.Translate(new Vector3(speed * Time.deltaTime, 0, 0));
    }

    void OnTimeExpire()
    {
        // When the time that the bullet has is up, we destroy it
        // We do this because we don't want the bullets to exist long after they are useful
        Destroy(gameObject);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        //When we enter a collision, we check if the other object has a Health component
        Health health = collision.gameObject.GetComponent<Health>();

        if (health != null)
        {
            // If it exists, we damage that health and destroy the game object
            health.Damage(damage);
            Destroy(gameObject);
        }
    }
}
