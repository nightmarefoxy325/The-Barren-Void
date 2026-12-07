using UnityEngine;

public class ItemsShopScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public GameObject WeaponsShopPrefab;
    MenuScene getinventory;
    public GameObject weaponshopactive;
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
        if (i==1)
        {
            for (int p = 0; p < getinventory.itemslots.Length; p++)
            {
                if (getinventory.itemslots[p].hasbeenused==false)
                {
                    getinventory.itemslots[p].btn.image.color = Color.green;
                    getinventory.itemslots[p].hasbeenused = true;
                    break;
                }
            }
        }
        else if (i==2)
        {

        }
        else if (i==3)
        {

        }
        else if (i==4)
        {

        }
        else if (i==5)
        {

        }
    }
    public void AccessWeaponsShop()
    {
        gameObject.SetActive(false);
        weaponshopactive.SetActive(true);
        
    }
}
