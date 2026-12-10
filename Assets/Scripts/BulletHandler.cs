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
                    enemystats.health -= dmg;
            }
            Destroy(gameObject);
        }
    }
    private void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}
