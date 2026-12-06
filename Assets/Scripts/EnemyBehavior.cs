using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Windows;
using UnityEngine.AI;
public class EnemyBehavior : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private int MoveSpeed;
    private int health;
    private int damage;
    private int PointsOnKill;
    private float attackRate;

    public SpriteRenderer EnemySprite;
    PointsBehavior points;
    public Transform Player; //So enemy can target player
    Rigidbody2D rb;
    private NavMeshAgent agent;



    void Start()
    {
        points = FindAnyObjectByType<PointsBehavior>();
        rb = GetComponent<Rigidbody2D>();
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            Player = playerObj.transform;
        }
    }

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (health<=0)
        {
            Die();
        }
        if (Player != null && agent.isOnNavMesh)
        {
            agent.SetDestination(Player.position);
            flipEnemySprite(agent.velocity.x);
        }
    }
    public void SpawnEnemy(int id)
    {
        if (id==1)
        {
            //Basic enemy
            damage = 20;
            MoveSpeed = 30;
            PointsOnKill = 300;
            health = 100;
            attackRate = 1.2F;
            EnemySprite.color = Color.red;
        }
        else if (id==2)
        {
            damage = 40;
            MoveSpeed = 60;
            PointsOnKill = 500;
            health = 70;
            attackRate = 3.0f;
            EnemySprite.color = Color.blue;
        }
        else if (id==3)
        {
            damage = 50;
            MoveSpeed = 40;
            health = 300;
            PointsOnKill = 500;
            attackRate = 0.8f;
            EnemySprite.color = Color.green;
        }
        else if (id == 4)
        {
            damage = 70;
            MoveSpeed = 20;
            health = 100;
            PointsOnKill = 500;
            attackRate = 1.2f;
            EnemySprite.color = Color.yellow;
        }
        else if (id==5)
        {
            damage = 80;
            MoveSpeed = 20;
            health = 500;
            PointsOnKill = 1000;
            attackRate = 1.3f;
            EnemySprite.color = Color.orange;
        }
        if(agent != null)
        {
            agent.speed = MoveSpeed;
        }
    }
    private void flipEnemySprite(float x)
    {
        if (x > 0)
        {
            transform.eulerAngles = new Vector3(0, 0, 0);
        }
        else if (x < 0)
        {
            transform.eulerAngles = new Vector3(0, 180, 0);
        }
    }
    private void Die()
    {
        points.points += PointsOnKill;
        Destroy(gameObject);
    }

    private void SpawnEnemyScript()
    {
        //This will never get called I just wanted to write down how to spawn it
        //GameObject newEnemy = Instantiate(enemyprefab, position, Quaternion.identity);
        //newEnemy.GetComponent<EnemyBehavior>().SpawnEnemy(1);   For spawning id as to allow enemy to gather attributes
    }
}
