using UnityEngine;

// A simple script tracking the health of a game object and destroy it when the health is less than or equal to 0
public class Health : MonoBehaviour
{
    public int health;

    public void Damage(int damage)
    {
        health -= damage;
        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }
}

