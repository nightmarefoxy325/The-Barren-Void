using System.Collections.Generic;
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
    private List<GameObject> enemiesInRange = new List<GameObject>();

    private AudioSource sounds;
    [SerializeField]
    public AudioClip lightclip;
    void Start()
    {
        health = 70;
        turretSprite = GetComponent<SpriteRenderer>();
        sounds = GetComponent<AudioSource>();
        //Timer to destroy turret
        Destroy(this.gameObject, 120f);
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
        if (TargetedEnemy==null)
        {
            TargetEnemies();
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
        enemiesInRange.RemoveAll(enemy => enemy == null);
        if (enemiesInRange.Count > 0)
        {
            TargetedEnemy = enemiesInRange[0];
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy") && !enemiesInRange.Contains(collision.gameObject))
        {
            enemiesInRange.Add(collision.gameObject);
            if (TargetedEnemy == null)
            {
                TargetedEnemy = enemiesInRange[0];
            }
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            enemiesInRange.Remove(collision.gameObject);
            if (collision.gameObject == TargetedEnemy)
            {
                TargetedEnemy = null;
                TargetEnemies();
            }
        }
    }
    private void TurretShoot()
    {
        Vector2 direction = ((Vector2)TargetedEnemy.transform.position - (Vector2)transform.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        if (Bullet == null)
        {
            ////Debug.Log("ERROR, BULLET NOT FOUND");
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
            sounds.PlayOneShot(lightclip);
        }
    }
}
