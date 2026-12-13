using System.Collections;
using TMPro;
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
    private EnemyData[] enemyRoster;
    //For invasion mode on the spawner, how long the relenting assault lasts; curr. = 45 seconds
    [SerializeField]
    private float invasionTimeMax;
    //Set the start of the budgets points; curr. = 15
    [SerializeField]
    private float budgetPoints;
    [SerializeField]
    private float spawnInterval;
    //O(1) Meta-Data for enemies
    [Header("Scene References")]
    [SerializeField]
    private Transform player;
    [SerializeField]
    private PointsBehavior points;
    private PlayerBehaviors playerScript;
    private FlowField flowField;
    //Serialize a Button for Ready
    [SerializeField]
    private GameObject readyButton;
    [SerializeField]
    private TMP_Text roundLabel;

    //Private formula for the budget, changes per wave;
    private float budgetIncreasePerWave;
    private int roundNumber = 0;
    //Public Read-only property
    public int RoundNumber => roundNumber;
    //Enemy counter
    private int activeEnemies = 0;
    //Button bool for the player so Game manager can spawn it in.
    public bool isPlayerReady = false;
    //Wave Types - Trash Overwhelm (all crabs and punchies)
    //           - All-Budget (normal)
    //           - Invasion (As many enemies, randomly from all spawns for invasionTimeMax)

    enum waveTypes { TrashOverwhelm, Normal, Invasion};
    private waveTypes lastWave;

    //Grab player behaviors
    private void Awake()
    {
        playerScript = player.GetComponent<PlayerBehaviors>();
        flowField = GetComponent<FlowField>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(WaveLoop());
    }
    private IEnumerator WaveLoop()
    {
        while(true)
        {
            //Yield until Player is READY, using a delegate
            if(readyButton != null)
            {
                readyButton.SetActive(true);
                roundLabel.enabled = true;
                //Adjust + 1 for visual (since brutes use 0-index)
                roundLabel.SetText("Round Number: " + (roundNumber + 1));
            }
            yield return new WaitUntil(() => isPlayerReady);
            //Flip for next round
            isPlayerReady = false;
            waveTypes wave;
            roundNumber++;
            budgetIncreasePerWave = BudgetIncrease();
            if(roundNumber > 1)
            {
                budgetPoints += budgetIncreasePerWave;
                wave = (waveTypes)Random.Range(0, 3);
                while(wave == lastWave)
                {
                    wave = (waveTypes)Random.Range(0, 3);
                }
            }
            else
            {
                //Wave 1, cannot have invasion
                 wave = (waveTypes)Random.Range(0, 2);
                while(wave == lastWave)
                {
                    wave = (waveTypes)Random.Range(0, 2);
                }
            }
            lastWave = wave;
            float remainingBudget = budgetPoints;
            //Switch case on wave for our spawner
            //Debug on different waves
            //Debug.Log($"Wave {roundNumber}: {wave}");
            switch (wave)
            {
                case waveTypes.TrashOverwhelm:
                    //Loop while budgetPoints > 0.5F; From 0 - 1, yield spawnInterval
                    while(remainingBudget >= 0.5F)
                    {
                        int randomIndex = Random.Range(0, 2);
                        EnemyData trash = enemyRoster[randomIndex];
                        remainingBudget -= trash.spawnPointCost;
                        SpawnEnemy(trash, player, playerScript, points, flowField);
                        yield return new WaitForSeconds(spawnInterval);
                    }
                    break;
                case waveTypes.Normal:
                    //while budgetpoints >0.5F, check round num 4 for brutes,
                    while(remainingBudget >= 0.5F)
                    {
                        float bruteCost = 0.75f;
                        int randomIndex;
                        if(roundNumber >= 4)
                        {
                            //Brutes can be spawned, thus full enemy index
                            randomIndex = Random.Range(0, enemyRoster.Length);
                        }
                        else
                        {
                            //Below round 4, no brutes
                            randomIndex = Random.Range(0, enemyRoster.Length - 1);
                        }
                        EnemyData enemy = enemyRoster[randomIndex];
                        // Brute check, and cost reduction
                        if(enemy.enemyName == "brute")
                        {
                            remainingBudget -= Mathf.Floor((enemy.spawnPointCost * bruteCost));
                        }
                        else
                        {
                            remainingBudget -= enemy.spawnPointCost;
                        }
                        SpawnEnemy(enemy, player, playerScript, points, flowField);
                        yield return new WaitForSeconds(spawnInterval);
                    }
                    break;
                case waveTypes.Invasion:
                    //Make an elapsed time, and check if less than invasion max
                    float elapsedTime = 0;
                    while(elapsedTime <= invasionTimeMax)
                    {
                        int randomIndex;
                        if (roundNumber >= 4)
                        {
                            //Brutes can be spawned, thus full enemy index
                            randomIndex = Random.Range(0, enemyRoster.Length);
                        }
                        else
                        {
                            //Below round 4, no brutes
                            randomIndex = Random.Range(0, enemyRoster.Length - 1);
                        }
                        EnemyData enemy = enemyRoster[randomIndex];
                        SpawnEnemy(enemy, player, playerScript, points, flowField);
                        yield return new WaitForSeconds(spawnInterval);
                        elapsedTime += spawnInterval;
                    }
                    break;

            }
            
            yield return new WaitUntil(() => activeEnemies <= 0);
        }
    }
    private void EnemyDeathListener()
    {
        //If called go down
        activeEnemies--;
    }
    //Listeners for Active Enemies
    private void OnEnable()
    {
        //Tune it with +=, using our function as a reference
        EnemyBehavior.OnEnemyDied += EnemyDeathListener;
    }
    private void OnDisable()
    {
        //Tune out with -=, we tune out to prevent memory leaks
        EnemyBehavior.OnEnemyDied -= EnemyDeathListener;
    }
    //Public helper for player method
    public void ReadyUp()
    {
        isPlayerReady = true;
        //Null-check the button, turn it off
        if(readyButton != null)
        {
            readyButton.SetActive(false);
            roundLabel.enabled = false;
        }
    }

    private void SpawnEnemy(EnemyData data, Transform player, PlayerBehaviors playerScript, PointsBehavior points, FlowField flowField)
    {
        //Random spawn, use enemy prefab, get enemy's component then init its data and increment our counter
        Transform spawnChoice = spawnPoints[Random.Range(0, spawnPoints.Length)];
        GameObject enemy = Instantiate(data.prefab, spawnChoice.GetChild(0).position, Quaternion.identity);
        EnemyBehavior enemyLogic = enemy.GetComponent<EnemyBehavior>();
        enemyLogic.Initialize(data, player, playerScript, points, flowField);
        activeEnemies++;        
    }
    private float BudgetIncrease()
    {
        //Formula: BASE[BudgetPoints] + W(IF ROUND EVEN THEN R//2 * 5) + X(Random 3 - 4)
        //We only calc W + X return addition
        float addition = 0;
        float m = 0;
        float x = 0;
        if(roundNumber % 2 == 0)
        {
            m = (roundNumber / 2) * 5F;
            addition += m;
        }
        x = Random.Range(3, 5);
        addition += x;
        return addition;
    }
}
