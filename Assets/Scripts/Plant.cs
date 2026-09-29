using UnityEngine;

public class Plant : MonoBehaviour
{
    public PlantData stats;
    private float health = 100f;
    public int plantCost = 50;

    void Start()
    {
        health = stats.maxHealth;
        plantCost = stats.cost;
    }
    
    public void TakeDamage(float damage)
    {
        health -= damage;
        
        if (health <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Destroy(gameObject);
    }
}