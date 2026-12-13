using System.Runtime.CompilerServices;
using UnityEngine;

public class BulletHandler : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    WeaponBehavior weaponstats;
    EnemyBehavior enemyscript;
    void Start()
    {
        weaponstats = GetComponent<WeaponBehavior>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }
        if (collision.gameObject.CompareTag("Enemy"))
        {
            EnemyBehavior enemystats = collision.gameObject.GetComponent<EnemyBehavior>();
            if (weaponstats == null)
            {
                weaponstats = FindAnyObjectByType<WeaponBehavior>();
            }
            if (weaponstats!=null && enemystats!=null)
            {
                    int cell = weaponstats.curindex;
                    float dmg = weaponstats.weapons[cell].Damage;
                    enemystats.TakeDamage(dmg);
                if (weaponstats.isrocket==true)
                {
                    float radius = 3f;
                    Collider2D[] successfulhits = Physics2D.OverlapCircleAll(transform.position, radius);
                    foreach (Collider2D hits in successfulhits)
                    {
                        EnemyBehavior SplashEffect = hits.GetComponent<EnemyBehavior>();
                        if (hits.CompareTag("Enemy"))
                        {
                            if (SplashEffect!=null)
                            {
                                SplashEffect.TakeDamage(40f);
                            }
                            
                        }
                    }
                }
            }
            Destroy(gameObject);
        }
    }
    //Swap to stay, so it locks on to all enemies until null - {DS}
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            EnemyBehavior enemystats = collision.gameObject.GetComponent<EnemyBehavior>();
            if (weaponstats == null)
            {
                weaponstats = FindAnyObjectByType<WeaponBehavior>();
            }
            if (weaponstats!=null && enemystats!=null)
            {
                int cell = weaponstats.curindex;
                float dmg = weaponstats.weapons[cell].Damage;
                enemystats.TakeDamage(dmg);
            }
        }
        if (collision.gameObject.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }
    }
    private void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}
