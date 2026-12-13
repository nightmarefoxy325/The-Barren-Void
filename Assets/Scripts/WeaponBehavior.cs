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
    public Sprite Rocket; //Since rocket has similar attributes to bullet, we will just change the image and apply the code here instead
    public GameObject SpawnRef;
    PlayerBehaviors playerscript;
    public bool isrocket;
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        ReferencePosition= GameObject.FindGameObjectWithTag("Player");
        playerSprite = player.GetComponent<SpriteRenderer>();
        points = FindFirstObjectByType<PointsBehavior>();
        weapons = new weaponfunctions[6];
        AddWeapon("Pistol", true, true, 1.2f, 40f, 10, "Bullet");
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
        //Check script and CanAct bool, to prevent shooting in death
        if(playerscript != null && !playerscript.CanAct)
        {
            return;
        }
        //UpdateSwordPosition();
        if (Input.GetKeyDown(KeyCode.E))
        {
            SwitchWeapon();
            Debug.Log("Total Cells: " + curindex);
        }
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            EquipWeapon(0);
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            EquipWeapon(1);
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            EquipWeapon(2);
        }
        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            EquipWeapon(3);
        }
        if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            EquipWeapon(4);
        }
        if (Input.GetKeyDown(KeyCode.Alpha6))
        {
            EquipWeapon(5);
        }
        if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;
        }
        else if (cooldownTimer <= 0f)
        {
            weaponfunctions current = weapons[curindex];
            {
                if (playerscript.inSafeZone==false && playerscript.Menuactive==false)
                {
                    if (weapons[curindex].weaponName=="Assault Rifle" || weapons[curindex].weaponName=="SMG")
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
    public void AddWeapon(string wName, bool isavail, bool isGun, float timer, float damage, float speed, string GunType)
    {
        for (int i=0;i<weapons.Length;i++)
        {
            if (weapons[i] == null)
            {
                weapons[i] = new weaponfunctions(wName, isGun, timer, damage, speed, GunType);
                weapons[i].available = isavail;
                break;
            }
        }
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
             isrocket = false;
            if (weapons[curindex].weaponName=="Rocket Launcher")
            {
                SpriteRenderer bulletrender = bulletClone.GetComponent<SpriteRenderer>();
                bulletrender.sprite = Rocket;
                bulletClone.transform.localScale *= 2f;
                isrocket = true;
            }
            if (weapons[curindex].weaponName=="Sniper Rifle")
            {
                BoxCollider2D bulletbox = bulletClone.GetComponent<BoxCollider2D>();
                bulletbox.isTrigger = true;
            }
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
