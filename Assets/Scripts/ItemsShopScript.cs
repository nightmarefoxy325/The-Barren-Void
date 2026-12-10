using UnityEngine;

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

    void Start()
    {
        getinventory = FindFirstObjectByType<MenuScene>(FindObjectsInactive.Include);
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
        if (i==1)
        {
            CycleThroughInventory(1, Medkit);
        }
        else if (i==2)
        {
            CycleThroughInventory(2, Battery);
        }
        else if (i==3)
        {
            CycleThroughInventory(3, Hammer);
        }
        else if (i==4)
        {
            CycleThroughInventory(4, Welder);
        }
        else if (i==5)
        {
            CycleThroughInventory(5, Turret);
        }
    }
    public void AccessWeaponsShop()
    {
        gameObject.SetActive(false);
        weaponshopactive.SetActive(true);
    }
    private void CycleThroughInventory(int id, Sprite image)
    {
        for (int p = 0; p < getinventory.itemslots.Length; p++)
        {
            if (getinventory.itemslots[p].hasbeenused == false)
            {
                getinventory.itemslots[p].btn.image.sprite = image;
                getinventory.itemslots[p].id = id;
                getinventory.itemslots[p].hasbeenused = true;
                break;
            }
        }
    }
}
