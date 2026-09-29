using UnityEngine;

public class PlantShooter : MonoBehaviour
{
    private PlantData stats;
    private GameObject prefab;
    private float fireRate = 1.5f;

    private float _fireTimer;

    void Start()
    {
        stats = gameObject.GetComponent<Plant>().stats;
        prefab = stats.projectile;
        fireRate = stats.fireRate;
    }

    void Update()
    {
        _fireTimer += Time.deltaTime;
        if (_fireTimer >= fireRate)
        {
            Shoot();
            _fireTimer = 0f;
        }
    }
    
    private void Shoot()
    {
        Instantiate(prefab, transform.position, Quaternion.identity);
    }
}
