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
    private Transform Player; //So enemy can target player; Now private since injected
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
    //Layer Mask for the Walls
    [SerializeField]
    private LayerMask wallLayer;
    private RaycastHit2D hit;
    private FlowField flowField;
    [SerializeField]
    private float closeRadius = 2.5f;
    [SerializeField]
    private float attackRange = 1.0f;
    private Vector2 flankOffset;
    //Ranged Info for enemy data that is booled for range
    [Header("Ranged Data")]
    [SerializeField]
    private bool isRanged = false;
    [SerializeField]
    private float shootRange;
    [SerializeField]
    private float bulletSpeed = 10f;
    [SerializeField]
    private GameObject bulletPrefab;
    [SerializeField]
    private Transform[] muzzlePoints;
    private AudioSource sounds;
    [Header("Sound Clips")]
    [SerializeField]
    private AudioClip shootClip;
    [SerializeField]
    private AudioClip hitClip;
    [SerializeField]
    private AudioClip deathClip;

    private void Awake()
    {
        //Use awake for caching components, to prevent null references
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        enemyCollider = GetComponent<Collider2D>();
        EnemySprite = GetComponent<SpriteRenderer>();
        sounds = GetComponent<AudioSource>();
        ////Debug.Log(wallLayer.value);
    }
    // Swapped to FixedUpdate so colliders won't stutter on walls
    void FixedUpdate()
    {
        //Early null checks to kick out of the loop        
        if(isDead || Player == null || playerscript == null)
        {
            return;
        }
        if(cd > 0)
        {
            cd -= Time.fixedDeltaTime;
        }
        if (!playerscript.inSafeZone &&!playerscript.playerisDead)
        {
            TargetPlayer();
        }
        else if (playerscript.inSafeZone)
        {
            rb.linearVelocity = Vector2.zero;
        }
    }
    public void Initialize(EnemyData data, Transform player, PlayerBehaviors pS, PointsBehavior p, FlowField fF)
    {
        //Get data.vars and set to our data
        health = data.maxHealth;
        MoveSpeed = data.moveSpeed;
        damage = data.damage;
        PointsOnKill = data.pointsOnKill;
        attackRate = data.attackRate;
        //Set internal vars to the variables
        Player = player;
        playerscript = pS;
        points = p;
        flowField = fF;
        //Angle + Flank Offset
        float radius = UnityEngine.Random.Range(0f, 360f) * Mathf.Deg2Rad;
        flankOffset = new Vector2(Mathf.Cos(radius), Mathf.Sin(radius));
        //Change the sprite features for enemy type
        EnemySprite.color = data.spriteTint;
        transform.localScale = new Vector3(data.scaleMultiplier, data.scaleMultiplier, 1);
    }
    private void FaceTarget(Vector2 targetPOS)
    {
        //Take Vector 2, and face the sprite towards an angle
        Vector2 dir = targetPOS - rb.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        rb.rotation = angle;
    }
    private void TargetPlayer()
    {
        //Make Face before check, always facing (easier logic)
        FaceTarget(Player.position);
        //Checks with bool can see, then uses flow field logic to get a direction towards player
        if(CanSeePlayer())
        {
            float dist = Vector2.Distance(rb.position, Player.position);
            if(isRanged && dist <= shootRange)
            {
                if(cd <= 0)
                {
                    Shoot();
                    cd = attackRate;
                    return;
                }
            }
            Vector2 Target = Player.position;
            if(dist <= closeRadius && dist > attackRange)
            {
                Target = (Vector2)Player.position + flankOffset * attackRange;
            }
            Vector2 moveDir = (Target - rb.position).normalized;
            rb.linearVelocity = moveDir * MoveSpeed;
        }
        else
        {
            if(flowField != null)
            {
                Vector2 moveDir = flowField.GetDirection(rb.position);
                if(moveDir != Vector2.zero)
                {
                    Vector2 nextPos = rb.position + moveDir * MoveSpeed * Time.fixedDeltaTime;
                    rb.linearVelocity = moveDir * MoveSpeed;
                }
            }
        }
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
        animator.ResetTrigger("Hit");
        animator.SetTrigger("Die");
        OnEnemyDied?.Invoke();
        //Call the death sound on point of death
        AudioSource.PlayClipAtPoint(deathClip, this.gameObject.transform.position);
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
        if (!playerscript.playerisDead)
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                if (cd > 0)
                {
                    //cd -= Time.fixedDeltaTime; Called in FixedUpdate {DS}
                    return;
                }

                ////Debug.Log("Player Has been Hit!");S
                if (playerscript != null)
                {
                    animator.SetTrigger("Attack");
                    if (!isRanged && shootClip != null)
                    {
                        //Play shootClip (melee)
                        sounds.PlayOneShot(shootClip);
                    }
                    if (playerscript.armor != 0)
                    {
                        playerscript.armor -= damage;
                        if (playerscript.armor <= 0)
                        {
                            playerscript.armor = 0;
                        }
                    }
                    else
                    {
                        playerscript.health -= damage;
                        if (playerscript.health <= 0)
                        {
                            playerscript.health = 0;
                        }
                    }

                }
                cd = attackRate;
            }
        }
    }
    private bool CanSeePlayer()
    {
        //Check if can see player, using wall layer and player
         hit = Physics2D.CircleCast(rb.position, 0.55f, (Player.position - (Vector3)rb.position).normalized, Vector2.Distance(rb.position, Player.position), wallLayer);
        bool CanSee = hit.collider == null;
        if(CanSee)
        {
            //Debug.DrawLine(rb.position, Player.position, CanSee ? Color.green : Color.red);
            return true;
        }
        else
        {
            //Debug.DrawLine(rb.position, Player.position, CanSee ? Color.green : Color.red);
            return false;
        }
        //Check the colors switch in debug, comment out
        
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
    public void TakeDamage(float amount)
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
            sounds.PlayOneShot(hitClip);
        }
    }
    private void Shoot()
    {
        animator.SetTrigger("Attack");
        sounds.pitch = UnityEngine.Random.Range(0.8F, 1.1F);
        //Loop the transforms
        foreach(Transform t in muzzlePoints)
        {
            //Make the rotation and direction
            Vector2 dir = ((Vector2)Player.position - (Vector2)t.position).normalized;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            //Create the bullet at muzzle
            GameObject bullet = Instantiate(bulletPrefab, t.position, Quaternion.Euler(0f, 0f, angle));
            //Set its damage to damage
            bullet.GetComponent<EnemyBullet>().damage = damage;
            //Velocity is to bullet speed
            bullet.GetComponent<Rigidbody2D>().linearVelocity = dir * bulletSpeed;
            sounds.PlayOneShot(shootClip);
        }
    }
}
