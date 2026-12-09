//Scriptable Object to allow one reference for our waves
//Take the Weapon Sprites and assemble the Prefabs and update the ED:
// Pistol: []; Rifle: []; Brute: [];
using UnityEngine;

[CreateAssetMenu(fileName = "EnemyData", menuName = "Scriptable Objects/EnemyData")]
public class EnemyData : ScriptableObject
{
    //Metadata of the enemy
    [Header("Identity & Visuals")]
    public string enemyName;
    public GameObject prefab; // Base_Alien(variants) or FloorCrab
    public Sprite weaponSprite;
    public Color spriteTint = Color.white;
    public float scaleMultiplier = 1f; // 0.5 for FloorCrab; 1.5 for Brutes

    //Combat Stats
    [Header("Combat Stats")]
    public int maxHealth = 100;
    public float moveSpeed = 3.5f; // Since PlayerSpeed is 5f
    public int damage = 15;
    public float attackRate = 1.2f;
    //Toggle switch for ranged fighters
    public bool isRanged = false;

    [Header("Game Manager & Economy")]
    public float spawnPointCost = 1f; // 0.5f; 1f; 5f;
    public int pointsOnKill = 10;
    public int minCashDrop = 5;
    public int maxCashDrop = 5;

    // Int Random.Range +1 includes maxCashDrop
    public int GetCashDrop()
    {
        return Random.Range(minCashDrop, maxCashDrop + 1);
    }
}
