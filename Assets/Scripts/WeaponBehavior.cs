using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UIElements;

public class WeaponBehavior : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    //this is where we will handle weapon functions
    //Weapons List:
    //Sword
    //Pistol/Revolver
    //Assault Rifle
    //Shotgun
    //Sniper Rifle
    //Rocket Launcher
    //Flamethrower (if we have the time)

    public class weaponfunctions
    {
        public string weaponName;
        public bool available;
        public bool isGun;  //for differentiating swords and guns
        public float FireRate; //For how often a player can shoot
        public float Damage;  //How much damage each bullet deals
        public float BulletSpeed;
        public string layerName = "Bullet"; //so we can manage collisions

        public weaponfunctions() { }
        public weaponfunctions(string name,bool gun, float cd, float dmg, float speed, string type)
        {
            weaponName = name;
            isGun = gun;
            FireRate = cd;
            Damage = dmg;
            BulletSpeed = speed;
            layerName = type;
        }

        //FUNCTION FOR ADDING WEAPON:
        //ADDWEAPON("weapon name, true (unless you're adding a sword variant), float cooldown, float damage, float bulletspeed, string ammotype ("bullet or rpg")
    }
    
    GameObject player;
    public GameObject ReferencePosition; //For where bullets spawn, I'm thinking player so we can do sprites for shooting
    private Vector3 BulletScale;
    public weaponfunctions[] weapons;
    public int curindex = 0; //Which weapon is selected;
    private SpriteRenderer playerSprite;
    //private GameObject SwordHitBox;
    private float cooldownTimer = 0f;
    PointsBehavior points;
    public GameObject Bullet;
    public GameObject SpawnRef;
    PlayerBehaviors playerscript;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        ReferencePosition= GameObject.FindGameObjectWithTag("Player");
        playerSprite = player.GetComponent<SpriteRenderer>();
        points = FindFirstObjectByType<PointsBehavior>();
        //SwordHitBox = GameObject.FindGameObjectWithTag("Sword");
        weapons = new weaponfunctions[6];
        //AddWeapon("Sword", true, false, 0.9f, 30f, 0, "Melee");
        AddWeapon("Pistol", true, true, 1.2f, 40f, 10, "Bullet");
        AddWeapon("Shotgun", true, true, 2.0f, 70f, 15, "Bullet");
        AddWeapon("Assault Rifle", true, true, 0.3f, 30f, 11, "Bullet");
        playerscript = player.GetComponent<PlayerBehaviors>();
        curindex = 0;
        if (weapons.Length > 0)
        {
            EquipWeapon(0);
        }

    }

    // Update is called once per frame
    void Update()
    {
        //UpdateSwordPosition();
        if (Input.GetKeyDown(KeyCode.E))
        {
            SwitchWeapon();
            Debug.Log("Total Cells: " + curindex);
        }
        
        if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;
        }
        else if (cooldownTimer <= 0f)
        {
            weaponfunctions current = weapons[curindex];
            if (weapons[curindex].isGun == false)
            {
                if (Input.GetMouseButtonDown(0))
                {
                    //SwingSword();
                    cooldownTimer = current.FireRate;
                    playerSprite.color = Color.red;

                    points.points += 500;
                }
            }
            else
            {
                if (playerscript.inSafeZone==false && playerscript.Menuactive==false)
                {
                    if (weapons[curindex].weaponName == "Assault Rifle")
                    {
                        if (Input.GetMouseButton(0))
                        {
                            Shoot(current);
                            cooldownTimer = current.FireRate; //Refresh Timer
                        }
                    }
                    else
                    {
                        if (Input.GetMouseButtonDown(0))
                        {
                            Shoot(current);
                            cooldownTimer = current.FireRate;
                        }
                    }
                }
            }
        }
    }
    //public List<GameObject> GetTaggedObjectsInHitbox(string targetTag) //I want to pass a list of enemies that will be hit
    //{
    //    List<Collider2D> allHits = new List<Collider2D>();
    //    List<GameObject> matchingObjects = new List<GameObject>();

    //    ContactFilter2D search = new ContactFilter2D();
    //    search.useTriggers = true;
    //    if (SwordHitBox != null)
    //    { 
    //        Collider2D hitbox = SwordHitBox.GetComponent<Collider2D>();
    //        Physics2D.OverlapCollider(hitbox, search, allHits);
    //    }
        

    //    foreach (Collider2D hits in allHits)
    //    {
    //        if (hits.gameObject != this.gameObject && !hits.CompareTag("Player") && hits.CompareTag(targetTag))
    //        {
    //            if (!matchingObjects.Contains(hits.gameObject))
    //            {
    //                matchingObjects.Add(hits.gameObject);
    //            }
    //        }
    //    }

    //    return matchingObjects;
    //}
    //void SwingSword()
    //{
    //    List<GameObject> hitEnemies = GetTaggedObjectsInHitbox("Enemy");
    //    foreach (GameObject enemies in hitEnemies)
    //    {
    //        //HANDLE DAMAGE FOR HIT MELEE ZOMBIES IN HERE, NO SCRIPT EXISTS YET SO IT WILL CREATE NULL CRASH
    //        //USE WEAPON[CURINDEX].DAMAGE AS THE UPDATE KEEPS TRACK OF WHICH WEAPON IS BEING USED
    //    }
    //}
    public void AddWeapon(string wName, bool isavail, bool isGun, float timer, float damage, float speed, string GunType)
    {
        weapons[curindex] = new weaponfunctions(wName, isGun, timer, damage, speed, GunType);
        curindex++;
    }
    private void Shoot(weaponfunctions ind) //ind=current index/current weapon equipped
    {
        Vector2 direction = playerscript.facingdir;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        if (Bullet==null)
        {
            Debug.Log("ERROR, BULLET NOT FOUND");
        }
        else
        {
            Vector2 spawnPos = (Vector2)player.transform.position + (direction * 0.5f);
            GameObject bulletClone = Instantiate(Bullet, SpawnRef.transform.position, Quaternion.Euler(0f, 0f, angle));
            Rigidbody2D bulletRb = bulletClone.GetComponent<Rigidbody2D>();
            bulletClone.AddComponent<BulletHandler>();
            if (bulletRb!=null)
            {
                bulletRb.linearVelocity = direction * weapons[curindex].BulletSpeed;
            }
            if (ind.weaponName=="Shotgun")
            {

                Vector2 perpendicular = new Vector2(-direction.y, direction.x);
                Vector3 finalSpawnPos1 = SpawnRef.transform.position + (Vector3)(perpendicular * 0.10f);
                Vector3 finalSpawnPos2 = SpawnRef.transform.position + (Vector3)(perpendicular * -0.10f);

                Vector2 finalDir1 = Quaternion.Euler(0f, 0f, 7f) * direction;
                Vector2 finalDir2 = Quaternion.Euler(0f, 0f, -7) * direction;

                float angle1 = Mathf.Atan2(finalDir1.y, finalDir1.x) * Mathf.Rad2Deg;
                float angle2 = Mathf.Atan2(finalDir2.y, finalDir2.x) * Mathf.Rad2Deg;
                GameObject BulletClone1 = Instantiate(Bullet, finalSpawnPos1, Quaternion.Euler(0f, 0f, angle1));
                GameObject BulletClone2 = Instantiate(Bullet, finalSpawnPos2, Quaternion.Euler(0f, 0f, angle2));
                BulletClone1.AddComponent<BulletHandler>();
                BulletClone2.AddComponent<BulletHandler>();

                Rigidbody2D Bullet1RB = BulletClone1.GetComponent<Rigidbody2D>();
                Rigidbody2D Bullet2RB = BulletClone2.GetComponent<Rigidbody2D>();
                if (Bullet1RB !=null && Bullet2RB!=null)
                {   
                    Bullet1RB.linearVelocity = finalDir1 * ind.BulletSpeed;
                    Bullet2RB.linearVelocity = finalDir2 * ind.BulletSpeed;
                }
            }
        }
    }
    //private void UpdateSwordPosition()
    //{
    //    Vector2 dir = playerscript.facingdir;
    //    if (dir == Vector2.zero) 
    //    {
    //        dir = Vector2.right;
    //    }
    //    Vector2 localDir = player.transform.InverseTransformDirection(dir);
    //    float swordDistance = 1.0f;
    //    SwordHitBox.transform.localPosition = localDir * swordDistance;
    //    float angle = Mathf.Atan2(localDir.y, localDir.x) * Mathf.Rad2Deg;
    //    SwordHitBox.transform.localRotation = Quaternion.Euler(0f, 0f, angle);
    //}
    void SwitchWeapon()
    {
        int startIndex = curindex;
        do
        {
            curindex = (curindex + 1) % weapons.Length;
            if (weapons[curindex] != null)
            {
                EquipWeapon(curindex);
                return;
            }
        } while (curindex != startIndex);
    }
    private void EquipWeapon(int index)
    {
        if (index < 0 || index >= weapons.Length || weapons[index] == null)
        {
            return;
        }
        curindex = index;
        Debug.Log("Equipped: " + weapons[index].weaponName);
    }
}
