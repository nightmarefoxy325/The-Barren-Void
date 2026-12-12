using Unity.VisualScripting;
using UnityEngine;

public class TurretScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float health;
    private GameObject TargetedEnemy;
    public GameObject Bullet;
    private float timer = 0f;
    SpriteRenderer turretSprite;

    void Start()
    {
        health = 70;
        turretSprite = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if (health<=0)
        {
            Destroy(gameObject);
        }
        if (timer>0f)
        {
            timer -= Time.deltaTime;
        }
        if (TargetedEnemy!=null)
        {
            if (TargetedEnemy.transform.position.x < transform.position.x)
            {
                turretSprite.flipX = true;
            }
            else if (TargetedEnemy.transform.position.x > transform.position.x)
            {
                turretSprite.flipX = false;
            }
            if (timer<=0f)
            {
                TurretShoot();
                timer = 0.7f;
            }  
        }
    }
    private void TargetEnemies()
    {

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (TargetedEnemy == null && collision.gameObject.CompareTag("Enemy"))
        {
            TargetedEnemy = collision.gameObject;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject==TargetedEnemy)
        {
            TargetedEnemy = null;
        }
    }
    private void TurretShoot()
    {
        Vector2 direction = ((Vector2)TargetedEnemy.transform.position - (Vector2)transform.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        if (Bullet == null)
        {
            Debug.Log("ERROR, BULLET NOT FOUND");
        }
        else
        {
            Vector2 spawnPos = (Vector2)transform.position + (direction * 0.5f);
            GameObject bulletClone = Instantiate(Bullet, spawnPos, Quaternion.Euler(0f, 0f, angle));
            Rigidbody2D bulletRb = bulletClone.GetComponent<Rigidbody2D>();
            bulletClone.AddComponent<BulletHandler>();
            if (bulletRb != null)
            {
                bulletRb.linearVelocity = direction * 14f;
            }
        }
    }
}
