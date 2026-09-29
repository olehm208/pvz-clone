using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("Projectile settings")]
    public float speed = 5f;
    public float damage = 25f;

    void Update()
    {
        transform.Translate(Vector3.right * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Zombies zombie = other.GetComponent<Zombies>();
        
        if (zombie != null)
        {
            zombie.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}