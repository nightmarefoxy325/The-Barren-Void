using UnityEngine;

public class LevelManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private GameObject enemySpawn;
    public GameObject enemyPrefab;
    void Start()
    {
        GameObject[] spawns = GameObject.FindGameObjectsWithTag("EnemySpawn");
        foreach (GameObject spawn in spawns)
        {
            Vector2 spawnloc = spawn.transform.position;
            GameObject newEnemy = Instantiate(enemyPrefab, spawn.transform.position, Quaternion.identity);
            newEnemy.GetComponent<EnemyBehavior>().SpawnEnemy(1);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
