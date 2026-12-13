using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class MenuScene : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public Slot[] itemslots;
    public GameObject menu;
    public bool sceneloaded = true;
    public bool istaken;  //Item slot is currently in Use
    public string ItemType;
    private float overdriveTimer;
    GameObject playerobject;
    public GameObject turret;
    public GameObject Wall;
    PlayerBehaviors playerscript;
    WeaponBehavior weaponscript;
    private bool activeOverdrive;
    float halfspeed;


    [System.Serializable]
    public class Slot
    {
        public Button btn;
        public bool hasbeenused;
        public int id; //this will be used to determine how we find what type of item we are dealing with

        //1-Medkit
        //2-Battery
        //3-Hammer
        //4-Welder
        //5-Turret
    }
    
    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerscript = playerObj.GetComponent<PlayerBehaviors>();
            weaponscript = playerObj.GetComponent<WeaponBehavior>();
        }
        overdriveTimer = 6.0f;
        playerobject = GameObject.FindWithTag("Player");
        for (int i=0;i<itemslots.Length;i++)
        {
            int index = i;

            itemslots[i].btn.onClick.AddListener(() => OnItemButtonClicked(index));
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (activeOverdrive)
        {
            if (overdriveTimer > 0)
            {
                overdriveTimer -= Time.deltaTime;
            }
            else
            {
                weaponscript.weapons[weaponscript.curindex].FireRate = weaponscript.weapons[weaponscript.curindex].FireRate * 2f;
                activeOverdrive = false;
            }
        }
    }
    void OnItemButtonClicked(int i)
    {
        if (itemslots[i].id ==1)
        {
            playerscript.health += 50;
            playerscript.stamina += 50f;
            if (playerscript.health > playerscript.maxhealth)
            {
                playerscript.health = playerscript.maxhealth;
            }
            itemslots[i].btn.image.sprite = null;
            itemslots[i].hasbeenused = false;
            itemslots[i].id = 0;
        }
        else if (itemslots[i].id ==2)
        {
            if (!activeOverdrive)
            {
                float baseCooldown = weaponscript.weapons[weaponscript.curindex].FireRate;
                halfspeed = weaponscript.weapons[weaponscript.curindex].FireRate * 0.5f;
                weaponscript.weapons[weaponscript.curindex].FireRate -= halfspeed;
                weaponscript.weapons[weaponscript.curindex].BulletSpeed *= 1.5f;
                activeOverdrive = true;
            }
            overdriveTimer = 6.0f;
            itemslots[i].btn.image.sprite = null;
            itemslots[i].hasbeenused = false;
            itemslots[i].id = 0;
        }
        else if (itemslots[i].id == 3)
        {
            float distToPlayer = 1.5f;
            Vector2 SpawnLoc= (Vector2)playerobject.transform.position + ((Vector2)playerobject.transform.right * distToPlayer);
            //Swapped LaserWall to spawn facing player objects rotation
            GameObject LaserWall = Instantiate(Wall, SpawnLoc, playerobject.transform.rotation);
            itemslots[i].btn.image.sprite = null;
            itemslots[i].hasbeenused = false;
            itemslots[i].id = 0;
        }
        else if (itemslots[i].id == 4)
        {
            if (playerscript.armor==playerscript.maxarmor)
            {
                //Invalid, player is at max
            }
            else
            {
                playerscript.armor += 50;
                if (playerscript.armor>playerscript.maxarmor)
                {
                    playerscript.armor = playerscript.maxarmor;
                }
                itemslots[i].btn.image.sprite = null;
                itemslots[i].hasbeenused = false;
                itemslots[i].id = 0;
            }
        }
        else if (itemslots[i].id == 5)
        {
            GameObject spawnedTurret = Instantiate(turret, playerobject.transform.position, Quaternion.identity);
            itemslots[i].btn.image.sprite = null;
            itemslots[i].hasbeenused = false;
            itemslots[i].id = 0;
        }
    }
    public void ShowMenu()
    {
        menu.SetActive(true);
    }
    public void CloseMenu()
    {
        menu.SetActive(false);
    }
}
