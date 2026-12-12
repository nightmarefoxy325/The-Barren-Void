using UnityEngine;

public class WeaponShop : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    MenuScene Getinventory;
    public GameObject ItemShop;
    WeaponBehavior weaponscript;
    void Start()
    {
        Getinventory = FindFirstObjectByType<MenuScene>(FindObjectsInactive.Include);
        weaponscript = FindAnyObjectByType<WeaponBehavior>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void PurchaseItem(int i)
    {
        if (i == 1)
        {
            weaponscript.AddWeapon("Assault Rifle", true, true, 0.3f, 30f, 11, "Bullet");
        }
        else if (i == 2)
        {
            
            weaponscript.AddWeapon("Shotgun", true, true, 2.0f, 70f, 15, "Bullet");
        }
        else if (i == 3)
        {
            weaponscript.AddWeapon("SMG", true, true, 0.1f, 15f, 15, "Bullet");
        }
        else if (i == 4)
        {
            weaponscript.AddWeapon("Sniper Rifle", true, true, 1.8f, 80f, 19, "Pierce");
        }
        else if (i == 5)
        {
            weaponscript.AddWeapon("Rocket Launcher", true, true, 2.0f, 80f, 13, "Rocket");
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
