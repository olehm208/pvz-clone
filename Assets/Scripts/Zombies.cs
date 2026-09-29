using UnityEngine;

public class Zombies : MonoBehaviour
{
    public ZombieData data;
    public AudioSource hitSound;
    private float health;
    private float moveSpeed;
    private float damage;
    private float attackInterval;

    private float _attackTimer;
    private Plant _targetPlant;
    private bool _isAttacking = false;

    public int currentLane { get; private set; }

    void Awake()
    {
        if (data != null)
        {
            health = data.maxHealth;
            damage = data.damage;
            attackInterval = data.attackInterval;
        }
    }

    public void Setup(int lane)
    {
        currentLane = lane;
        
        if (data != null)
        {
            moveSpeed = Random.Range(data.moveSpeedRange.x, data.moveSpeedRange.y);
        }
    }

    void Update()
    {
        if (_isAttacking)
        {
            AttackState();
        }
        else
        {
            MoveState();
        }
    }

    private void MoveState()
    {
        transform.Translate(Vector3.left * moveSpeed * Time.deltaTime);
    }

    private void AttackState()
    {
        if (_targetPlant != null) 
        {
            _attackTimer += Time.deltaTime;
            if (_attackTimer >= attackInterval)
            {
                _targetPlant.TakeDamage(damage);
                _attackTimer = 0f;
            }
        }
        else
        {
            _isAttacking = false;
        }
    }

    public void TakeDamage(float damageAmount)
    {
        int RandomIndex = Random.Range(0, data.hitSound.Length);
        hitSound.PlayOneShot(data.hitSound[RandomIndex]);
        health -= damageAmount;
        if (health <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        int randomIndex = Random.Range(0, data.deathSound.Length);
        PlayDeathSound(data.hitSound[randomIndex]);
        PlayDeathSound(data.deathSound[randomIndex]);
        GameManager.Instance.OnEnemyDefeated();
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Plant encounteredPlant = other.GetComponent<Plant>();

        if (encounteredPlant != null && !_isAttacking)
        {
            _isAttacking = true;
            _targetPlant = encounteredPlant;

            _attackTimer = attackInterval;
        }
    }
    private void PlayDeathSound(AudioClip clip)
    {
        // Create a temporary empty GameObject
        GameObject tempAudioObject = new GameObject("TempDeathSound");
        
        // Add an AudioSource to it
        AudioSource tempAudioSource = tempAudioObject.AddComponent<AudioSource>();
        
        // Configure it to match your zombie's settings
        tempAudioSource.clip = clip;
        tempAudioSource.spatialBlend = 0f; // 0 forces 2D sound (no distance falloff)
        tempAudioSource.volume = hitSound.volume; // Matches the volume of your existing AudioSource
        
        // Play the sound
        tempAudioSource.Play();
        
        // Destroy the temporary GameObject exactly when the clip finishes playing
        Destroy(tempAudioObject, clip.length);
    }
}