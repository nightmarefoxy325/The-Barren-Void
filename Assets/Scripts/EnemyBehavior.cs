//Cleared unused using, adding system to invoke a static event
using UnityEngine;
using System;

public class EnemyBehavior : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private float MoveSpeed;
    public float health;
    private int damage;
    private int PointsOnKill;
    private float attackRate;

    private SpriteRenderer EnemySprite;
    PointsBehavior points;
    public Transform Player; //So enemy can target player
    Rigidbody2D rb;
    private PlayerBehaviors playerscript;
    private float cd;
    // Adding Animator and Collider for the Enemy
    private Animator animator;
    private Collider2D enemyCollider;
    //Bool for death check
    private bool isDead = false;
    //This is our event action to pass to GameManager to maintain o(1) death event
    public static event Action OnEnemyDied;

    private void Awake()
    {
        //Use awake for caching components, to prevent null references
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        enemyCollider = GetComponent<Collider2D>();
        EnemySprite = GetComponent<SpriteRenderer>();
    }
    void Start()
    {
        points = FindAnyObjectByType<PointsBehavior>();
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        playerscript= GameObject.FindAnyObjectByType<PlayerBehaviors>();
        //Testing
        if (playerObj != null)
        {
            Player = playerObj.transform;
        }
    }

    // Swapped to FixedUpdate so colliders won't stutter on walls
    void FixedUpdate()
    {
        //Early null checks to kick out of the loop        
        if(isDead || Player == null || playerscript == null)
        {
            return;
        }
        if (!playerscript.inSafeZone)
        {
            TargetPlayer();
        }
        else if (playerscript.inSafeZone)
        {

        }
    }
    public void Initialize(EnemyData data)
    {
        //Get data.vars and set to our data
        health = data.maxHealth;
        MoveSpeed = data.moveSpeed;
        damage = data.damage;
        PointsOnKill = data.pointsOnKill;
        attackRate = data.attackRate;
        //Change the sprite features for enemy type
        EnemySprite.color = data.spriteTint;
        transform.localScale = new Vector3(data.scaleMultiplier, data.scaleMultiplier, 1);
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
    private void TargetPlayer()
    {
        Vector2 Target = Player.transform.position;
        Vector2 moveTarget = Vector2.MoveTowards(rb.position, Target, MoveSpeed * Time.fixedDeltaTime);
        float moveDirectionX = Target.x - rb.position.x;
        flipEnemySprite(moveDirectionX);
        rb.MovePosition(moveTarget);
    }
    private void Die()
    {
        //Activate bool, deactivate collider, set velocity to zero
        isDead = true;
        enemyCollider.enabled = false;
        rb.linearVelocity = Vector2.zero;
        //Check points
        if(points != null)
        {
            points.points += PointsOnKill;
        }
        animator.SetTrigger("Die");
        OnEnemyDied?.Invoke();
        //Overload Destroy to delay for animation (about 0.5 - 0.8f) -> WILL TEST
        Destroy(gameObject, 0.5f);
    }
    private void OnCollisionStay2D(Collision2D collision)
    {
        //Check if dead
        if(isDead)
        {
            return;
        }
        if (collision.gameObject.CompareTag("Player"))
        {
            if (cd > 0)
            {
                cd -= Time.fixedDeltaTime;
                return;
            }

            Debug.Log("Player Has been Hit!");
            if (playerscript != null)
            {
                animator.SetTrigger("Attack");
                playerscript.health -= damage;
            }
            cd = attackRate;
        }
    }

    private void SpawnEnemyScript()
    {
        //This will never get called I just wanted to write down how to spawn it
        //GameObject newEnemy = Instantiate(enemyprefab, position, Quaternion.identity);
        //newEnemy.GetComponent<EnemyBehavior>().SpawnEnemy(1);   For spawning id as to allow enemy to gather attributes

        //{DS} - Left this fucntionfor notes, using EnemyData,
        //       we can set the values and get them via public void Initialize(EnemyData data)
        //       tint the sprite, and scale via scalar reference
    }
    //Public method for enemy to take damage for your bullet method
    public void TakeDamage(int amount)
    {
        //Check if dead, subtract from health, check health for death
        //else hit animation
        if(isDead)
        {
            return;
        }
        health -= amount;
        if(health <= 0)
        {
            Die();
        }
        else
        {
            //Animator trigger
            animator.SetTrigger("Hit");
        }
    }
}
