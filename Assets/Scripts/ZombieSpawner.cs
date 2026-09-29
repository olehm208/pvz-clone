using System.Collections;
using UnityEngine;

[System.Serializable]
public class Wave
{
    public string waveName = "Wave 1";
    public int zombieCount = 5;
    public float spawnInterval = 3f;
    public float delayBeforeWave = 5f; // Time to wait before this wave starts
    public GameObject[] allowedPrefabs; // Allows you to mix different zombie types per wave
}

public class ZombieSpawner : MonoBehaviour
{
    [Header("Wave Settings")]
    public Wave[] waves;
    public float spawnXPosition = 10f;

    [Header("Grid")]
    public Grid grid;

    void Start()
    {
        // Start the wave spawning process when the game begins
        StartCoroutine(SpawnWavesRoutine());
    }

    private IEnumerator SpawnWavesRoutine()
    {
        for (int i = 0; i < waves.Length; i++)
        {
            Wave currentWave = waves[i];
            Debug.Log($"Next wave: {currentWave.waveName} starting in {currentWave.delayBeforeWave} seconds...");
            
            // Wait for the delay before starting the wave
            yield return new WaitForSeconds(currentWave.delayBeforeWave);

            // Spawn the zombies for this wave
            for (int z = 0; z < currentWave.zombieCount; z++)
            {
                SpawnZombie(currentWave);
                
                // Wait before spawning the next zombie (unless it's the last one)
                if (z < currentWave.zombieCount - 1)
                {
                    yield return new WaitForSeconds(currentWave.spawnInterval);
                }
            }
        }

        // Once the loop finishes, all waves have been spawned
        Debug.Log("All waves have been spawned!");
        GameManager.Instance.SetAllWavesSpawned();
    }

    private void SpawnZombie(Wave wave)
    {
        if (wave.allowedPrefabs.Length == 0)
        {
            Debug.LogError("No zombie prefabs assigned to this wave!");
            return;
        }

        int randomLane = Random.Range(0, grid.rows);

        float gridHeight = (grid.rows - 1) * grid.cellSize;
        float offsetY = -gridHeight / 2f;
        float laneYPosition = (randomLane * grid.cellSize) + offsetY;
        
        Vector3 spawnPosition = new Vector3(spawnXPosition, laneYPosition, 0);
        
        // Pick a random zombie prefab from the allowed list for this wave
        GameObject prefabToSpawn = wave.allowedPrefabs[Random.Range(0, wave.allowedPrefabs.Length)];
        
        GameObject spawnedZombie = Instantiate(prefabToSpawn, spawnPosition, Quaternion.identity);
        Zombies zombieScript = spawnedZombie.GetComponent<Zombies>();
        
        if (zombieScript != null)
        {
            zombieScript.Setup(randomLane);
        }

        // Tell the GameManager a new zombie exists
        GameManager.Instance.AddActiveZombie();
    }
}