using System;
using UnityEngine;

//This manages: Prefabs to drop on Enemies
//also is the spawn + enemy manager
//Budget Points for the Spawning of Enemies;
//Enemy Data (SP = Spawn Points):
//  - "Trash": (0.5F || 0.25F)SP; Crabs(10pts, $5); Punchies(50pts, $15)
//  - "Grunts": 1SP; Pistoliers(80pts, $(rand(30-50)) Rifleman(120pts, $(rand(30-50))
//  - "Gold": 5SP; Brutes(250pts, $150)
// {DS; 12/5/26; Attach: GameManager Object}

public class GameManager : MonoBehaviour
{
    //Use an array for: Collectables, Spawn Points, EnemyPrefabs
    [Header("Object Arrays & Data")]
    //SpawnPoint objects, their transforms for spawning enemies, and toggling the sprite to "Exposed"
    [SerializeField]
    private Transform[] spawnPoints;
    //Enemy Prefabs, we map their IDs to what gets spawned
    [SerializeField]
    private GameObject[] enemyPrefabs;
    //For invasion mode on the spawner, how long the relenting assault lasts; curr. = 45 seconds
    [SerializeField]
    private float invasionTimeMax;
    //Set the start of the budgets points; curr. = 15
    [SerializeField]
    private int budgetPoints;
    private int roundNumber = 0;
    private int playerScore = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
