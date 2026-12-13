using UnityEngine;
using TMPro;
public class ItemsShopScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public GameObject WeaponsShopPrefab;
    MenuScene getinventory;
    public GameObject weaponshopactive;
    public Sprite Welder;  //Repairs Armor
    public Sprite Turret;
    public Sprite Medkit;  //Heals Player
    public Sprite Battery; //Overcharge Weapon
    public Sprite Hammer; //Barrier
    [SerializeField]
    private TMP_Text Cost1Disp;
    [SerializeField]
    private TMP_Text Cost2Disp;
    [SerializeField]
    private TMP_Text Cost3Disp;
    [SerializeField]
    private TMP_Text Cost4Disp;
    [SerializeField]
    private TMP_Text Cost5Disp;
    private int cost1;
    private int cost2;
    private int cost3;
    private int cost4;
    private int cost5;
    private PointsBehavior points;

    void Start()
    {
        cost1 = 300;
        cost2 = 400;
        cost3 = 600;
        cost4 = 300;
        cost5 = 700;
        Cost1Disp.text = cost1.ToString("F0");
        Cost2Disp.text = cost2.ToString("F0");
        Cost3Disp.text = cost3.ToString("F0");
        Cost4Disp.text = cost4.ToString("F0");
        Cost5Disp.text = cost5.ToString("F0");
        getinventory = FindFirstObjectByType<MenuScene>(FindObjectsInactive.Include);
        points = FindAnyObjectByType<PointsBehavior>();
        if (weaponshopactive == null && WeaponsShopPrefab != null)
        {
            weaponshopactive = Instantiate(WeaponsShopPrefab);
            weaponshopactive.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void ExitShop()
    {
        gameObject.SetActive(false);
    }
    public void PurchaseItem(int i)
    {
        //1-Medkit
        //2-Battery
        //3-Hammer
        //4-Welder
        //5-Turret
        if (i==1 && points.points>= cost1 && CycleThroughInventory(1, Medkit))
        {
            points.points -= cost1;
        }
        else if (i==2 && points.points >= cost2 && CycleThroughInventory(2, Battery))
        {
            points.points -= cost2;
        }
        else if (i==3 && points.points >= cost3 && CycleThroughInventory(3, Hammer))
        {
            points.points -= cost3;
        }
        else if (i==4 && points.points >= cost4 && CycleThroughInventory(4, Welder))
        {
            points.points -= cost4;
        }
        else if (i==5 && points.points >= cost5 && CycleThroughInventory(5, Turret))
        {
            points.points -= cost5;
        }
    }
    public void AccessWeaponsShop()
    {
        gameObject.SetActive(false);
        weaponshopactive.SetActive(true);
    }
    private bool CycleThroughInventory(int id, Sprite image)
    {
        for (int p = 0; p < getinventory.itemslots.Length; p++)
        {
            if (getinventory.itemslots[p].hasbeenused == false)
            {
                getinventory.itemslots[p].btn.image.sprite = image;
                getinventory.itemslots[p].id = id;
                getinventory.itemslots[p].hasbeenused = true;
                return true;
            }
        }
        return false;
    }
}
