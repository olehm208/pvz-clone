using UnityEngine;
[CreateAssetMenu(fileName = "NewZombie", menuName = "Tower Defense/Zombie Data")]
public class ZombieData : ScriptableObject
{
    public string zombieName;
    public float maxHealth;
    public float damage;
    public Vector2 moveSpeedRange;
    public float attackInterval;

    public GameObject zombiePrefab;
    public GameObject deathEffectPrefab;
    public AudioClip[] hitSound;
    public AudioClip[] deathSound;
}