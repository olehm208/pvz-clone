using UnityEngine;
using UnityEngine.SceneManagement; // Потрібно для Restart

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; } // Синглтон для зручного доступу

    [Header("Resources")]
    public int currentSun = 50; // Додайте ресурс Sun
    public float sunGenerateInterval = 5f; 
    public int sunPerInterval = 25;
    private float _sunTimer;

    [Header("Gameplay Loop")]
    private int _activeZombies = 0;
    private bool _allWavesSpawned = false;
    private bool _isGameOver = false;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    void Update()
    {
        if (_isGameOver) return;
        _sunTimer += Time.deltaTime;
        if (_sunTimer >= sunGenerateInterval)
        {
            currentSun += sunPerInterval;
            _sunTimer = 0f;
            Debug.Log($"Sun згенеровано! Поточний баланс: {currentSun}");
        }
        if(Input.GetKeyDown(KeyCode.R))
        {
            RestartGame();
        }
    }
    public void AddActiveZombie()
    {
        _activeZombies++;
    }
    public bool CanAfford(int cost)
    {
        return currentSun >= cost;
    }

    public void SpendSun(int cost)
    {
        currentSun -= cost;
        Debug.Log($"Витрачено {cost} Sun. Залишок: {currentSun}");
    }

    public void OnEnemyDefeated()
    {
        _activeZombies--;
        CheckWinCondition();
    }
    public void SetAllWavesSpawned()
    {
        _allWavesSpawned = true;
        CheckWinCondition();
    }
    private void CheckWinCondition()
    {
        if (_isGameOver) return;

        // If the spawner is done AND the player has cleared the board, they win
        if (_allWavesSpawned && _activeZombies <= 0)
        {
            _isGameOver = true;
            Debug.Log("WIN! Ви перемогли всіх ворогів.");
            Time.timeScale = 0f;
        }
    }

    public void TriggerGameOver()
    {
        _isGameOver = true;
        Debug.Log("GAME OVER! Зомбі пройшли захист.");
        Time.timeScale = 0f; 
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}