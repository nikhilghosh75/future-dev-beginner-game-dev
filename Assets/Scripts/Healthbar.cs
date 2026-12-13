using UnityEngine;
using UnityEngine.UI;

// The healthbar references the Health script to show the value of its health
public class Healthbar : MonoBehaviour
{
    // References to the health references and the slider changed
    public Health health;
    public Slider slider;

    // For simplicity, we assume the Health script starts at the maximum and only goes downward
    // This enables us to calculate the percentage in Update
    int maximumHealth;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        maximumHealth = health.health;
    }

    // Update is called once per frame
    void Update()
    {
        slider.value = (float)health.health / (float)maximumHealth;
    }
}
