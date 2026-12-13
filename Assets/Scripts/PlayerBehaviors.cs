using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerBehaviors : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private Rigidbody2D player_rb;

    [SerializeField]
    private float MovementSpeed;
    private float BaseMovementSpeed;


    public float health;   //Current health
    public int maxhealth;//Max amount of health for health, so health can heal and max health can change
    public int armor;    //Current armor health
    public int maxarmor; //Max amount of health for armor, so armor can heal and max armor can change
    public float stamina;
    public int maxstamina;
    SpriteRenderer playersprite;
    public Transform respawnPoint;

    public TMP_Text LivesDisp;
    public TMP_Text HealthDisp;
    public TMP_Text StaminaDisp;
    public TMP_Text armorDisp;
    public Vector2 facingdir;
    private float StaminaRegen = 10f;
    private float countdown;
    private bool validMove;
    public bool playerisDead;
    public GameObject ItemShop;
    private float deathTimer = 5.0f;
    private float knockoutTimer = 3.0f;
    public GameObject InventoryMenuPrefab;
    private GameObject InventoryMenuActive;
    public GameObject WeaponShopMenu;
    public bool Menuactive;
    private Animator animationHandler;
    public bool inSafeZone;

    public int lives;  //Current number of lives
    public int maxlives = 5;  //Max number of lives, do not want to change this as to make sure displays work fine
    //Read-Only bool for preventing input in death
    public bool CanAct => validMove;
    void Start()
    {
        lives = 3;
        health = 100;
        maxhealth = 100;
        armor = 0; //Player should not spawn with armor
        maxarmor = 50;
        stamina = 100;
        maxstamina = 100;
        playersprite = GetComponent<SpriteRenderer>();
        player_rb = GetComponent<Rigidbody2D>();
        BaseMovementSpeed = 5;
        MovementSpeed = BaseMovementSpeed;
        countdown = 1f;
        validMove = true;
        animationHandler = GetComponent<Animator>();
        playerisDead = false;
        transform.rotation = Quaternion.Euler(0f, 0f, -90f);

        if (InventoryMenuActive == null && InventoryMenuPrefab != null)
        {
            InventoryMenuActive = Instantiate(InventoryMenuPrefab);
            InventoryMenuActive.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(Time.timeScale == 0f)
        {
            return;
        }
        MovePlayer();
        HealthDisp.text = health.ToString("F0");
        StaminaDisp.text = stamina.ToString("F0");
        LivesDisp.text = lives.ToString("F0");
        armorDisp.text = armor.ToString("F0");
        if (CanAct && Input.GetKeyDown(KeyCode.M))
        {
            if (InventoryMenuActive == null)
            {
                InventoryMenuActive = Instantiate(InventoryMenuPrefab);
                InventoryMenuActive.SetActive(false);
            }
            if (InventoryMenuActive.activeInHierarchy)
            {
                InventoryMenuActive.SetActive(false);
                Menuactive = false;
            }
            else
            {
                InventoryMenuActive.SetActive(true);
                Menuactive = true;
            }
        }
        if (health<=0)
        {
            //Commented since display is updated in LN#78 {DS}
            //LivesDisp.text = 0.ToString("F0");
            Die();
        }
    }
    void MovePlayer()
    {
        //Add a bool check to prevent sliding while dead {DS}
        if(!validMove)
        {
            animationHandler.SetBool("isWalking", false);
            player_rb.linearVelocity = Vector2.zero;
            return;
        }

        float inputHorizontal = Input.GetAxisRaw("Horizontal");
        float inputVertical = Input.GetAxisRaw("Vertical");
        bool isMoving = inputHorizontal != 0 || inputVertical != 0;
        if (Input.GetKey(KeyCode.LeftShift) && isMoving && stamina > 0 || Input.GetKey(KeyCode.RightShift) && isMoving && stamina > 0)
        {
            MovementSpeed = BaseMovementSpeed * 1.3f;
            stamina -= 0.2f;
            animationHandler.SetBool("isWalking", true);
            animationHandler.speed = 1.8f;
        }
        else
        {
            MovementSpeed = BaseMovementSpeed;
            animationHandler.speed = 1f;
        }
        player_rb.linearVelocity = new Vector2(inputHorizontal * MovementSpeed, inputVertical * MovementSpeed);
        if (isMoving)
        {
            animationHandler.SetBool("isWalking", true);
            countdown = 1f;
            facingdir = new Vector2(inputHorizontal, inputVertical).normalized;
            float angle = Mathf.Atan2(facingdir.y, facingdir.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }
        else
        {
            animationHandler.SetBool("isWalking", false);
            if (stamina < maxstamina)
            {
                if (countdown > 0)
                {
                    countdown -= Time.deltaTime;
                }
                if (countdown <= 0)
                {
                    stamina += StaminaRegen * Time.deltaTime;
                    stamina = Mathf.Clamp(stamina, 0f, maxstamina);
                }
                float angle = Mathf.Atan2(facingdir.y, facingdir.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.Euler(0f, 0f, angle);
            }
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Shop"))
        {
            ItemShop.SetActive(true);
            Menuactive = true;
        }
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Shop"))
        {
            ItemShop.SetActive(false);
            Menuactive = false;
            ItemsShopScript shopScript = ItemShop.GetComponent<ItemsShopScript>();
            if (shopScript != null && shopScript.weaponshopactive != null)
            {
                shopScript.weaponshopactive.SetActive(false);
            }
        }
    }

    private void Die()
    {
        //Player has reached 0 health, reset conditions or handle actual death
        if (lives==0)
        {
            if (deathTimer>0)
            {
                animationHandler.SetBool("IsDead", true);
                validMove = false;
                deathTimer -= Time.deltaTime;
            }
            else
            {
                animationHandler.SetBool("IsDead", false);
                SceneManager.LoadScene("GameOver");
            }
            //Move Player to GameOver Screen
        }
        else
        {
            //Player has died but still has backup lives, respawn to checkpoint and remove lives
            //Check the bool, and prevent multiple fires of lives-- {DS};
            if(!playerisDead)
            {
                validMove = false;
                playerisDead = true;
                animationHandler.Play("PlayerUnconscious");
            }
            if (knockoutTimer > 0)
            {
                animationHandler.SetBool("KnockedOut", true);
                knockoutTimer -= Time.deltaTime;
            }
            else
            {
                animationHandler.SetBool("KnockedOut", false);
                gameObject.transform.position = respawnPoint.position;
                player_rb.position = respawnPoint.position;
                health = 100;
                lives--;
                validMove = true;
                playerisDead = false;
                knockoutTimer = 5.0f;

            }
        }
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("SafeZone"))
        {
            inSafeZone = true;

        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("SafeZone"))
        {
            inSafeZone = false;
        }
    }
}
