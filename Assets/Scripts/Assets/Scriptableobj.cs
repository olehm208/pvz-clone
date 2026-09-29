using System;
using UnityEngine;

[CreateAssetMenu(fileName = "NewPlant", menuName = "Tower Defense/Plant Data")]
public class PlantData : ScriptableObject
{
    public string plantName;
    public int cost;            // Вартість посадки у ресурсах Sun
    public float maxHealth;     // Максимальне здоров'я
    public float fireRate;      // Швидкість стрільби
    public GameObject projectile; // Яким снарядом стріляє
}
