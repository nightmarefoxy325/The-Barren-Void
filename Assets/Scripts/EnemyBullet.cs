using UnityEngine;
//Attach to Enemy Bullet Prefab
public class EnemyBullet : MonoBehaviour
{
    public int damage;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //Check collisions, wall, player;
        if (collision.gameObject.CompareTag("Wall"))
        {
            Destroy(this.gameObject);
        }
        if(collision.gameObject.CompareTag("Player"))
        {
            PlayerBehaviors p = collision.GetComponent<PlayerBehaviors>();
            if (p != null)
            {
                if(p.armor != 0)
                {
                    p.armor -= damage;
                    if(p.armor <= 0)
                    {
                        p.armor = 0;
                    }
                }
                else
                {
                    p.health -= damage;
                    if(p.health <= 0)
                    {
                        p.health = 0;
                    }
                }
            }
            Destroy(this.gameObject);
        }
    }

}
