using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class WeaponShop : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    MenuScene Getinventory;
    public GameObject ItemShop;
    WeaponBehavior weaponscript;
    public TMP_Text Price1;
    public TMP_Text Price2;
    public TMP_Text Price3;
    public TMP_Text Price4;
    public TMP_Text Price5;
    private int cost1;
    private int cost2;
    private int cost3;
    private int cost4;
    private int cost5;
    private bool purchasedWep1;
    private bool purchasedWep2;
    private bool purchasedWep3;
    private bool purchasedWep4;
    private bool purchasedWep5;
    private PointsBehavior points;
    //QoL: WeaponButtons for Disabling interaction
    [Header("Weapon Buttons")]
    [SerializeField]
    private Button weaponBTN1;
    [SerializeField]
    private Button weaponBTN2;
    [SerializeField]
    private Button weaponBTN3;
    [SerializeField]
    private Button weaponBTN4;
    [SerializeField]
    private Button weaponBTN5;

    void Start()
    {
        Getinventory = FindFirstObjectByType<MenuScene>(FindObjectsInactive.Include);
        weaponscript = FindAnyObjectByType<WeaponBehavior>();
        points = FindAnyObjectByType<PointsBehavior>();
        cost1 = 800;
        cost2 = 2000;
        cost3 = 5000;
        cost4 = 10000;
        cost5 = 30000;
        //cost1 = 0;
        //cost2 = 0;
        //cost3 = 0;
        //cost4 = 0;
        //cost5 = 0;
        string cost1str = cost1.ToString("F0");
        string cost2str = cost2.ToString("F0");
        string cost3str = cost3.ToString("F0");
        string cost4str = cost4.ToString("F0");
        string cost5str = cost5.ToString("F0");
        Price1.text = cost1str;
        Price2.text = cost2str;
        Price3.text = cost3str;
        Price4.text = cost4str;
        Price5.text = cost5str;

        purchasedWep1 = false;
        purchasedWep2 = false;
        purchasedWep3 = false;
        purchasedWep4 = false;
        purchasedWep5 = false;
        weaponBTN1.interactable = true;
        weaponBTN2.interactable = true;
        weaponBTN3.interactable = true;
        weaponBTN4.interactable = true;
        weaponBTN5.interactable = true;

    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void PurchaseItem(int i)
    {
        if (i == 1 && points.points>=cost1 && !purchasedWep1)
        {
            weaponscript.AddWeapon("Assault Rifle", true, true, 0.3f, 30f, 11, "Bullet");
            purchasedWep1 = true;
            points.points -= cost1;
            weaponBTN1.interactable = false;
            
        }
        else if (i == 2 && points.points >= cost2 && !purchasedWep2)
        {
            weaponscript.AddWeapon("Shotgun", true, true, 2.0f, 50f, 15, "Bullet");
            purchasedWep2 = true;
            points.points -= cost2;
            weaponBTN2.interactable = false;
        }
        else if (i == 3 && points.points >= cost3 && !purchasedWep3)
        {
            weaponscript.AddWeapon("SMG", true, true, 0.1f, 15f, 15, "Bullet");
            purchasedWep3 = true;
            points.points -= cost3;
            weaponBTN3.interactable = false;
        }
        else if (i == 4 && points.points >= cost4 && !purchasedWep4)
        {
            weaponscript.AddWeapon("Sniper Rifle", true, true, 1.8f, 80f, 19, "Pierce");
            purchasedWep4 = true;
            points.points -= cost4;
            weaponBTN4.interactable = false;
        }
        else if (i == 5 && points.points >= cost5 && !purchasedWep5)
        {
            weaponscript.AddWeapon("Rocket Launcher", true, true, 2.0f, 80f, 13, "Rocket");
            purchasedWep5 = true;
            points.points -= cost5;
            weaponBTN5.interactable = false;
        }
    }
    public void AccessItemsShop()
    {
        gameObject.SetActive(false);
        if (ItemShop != null)
        {
            ItemShop.SetActive(true);
        }
    }
    private void ImpactButton()
    {

    }
}
