using UnityEngine;

public class WeaponShop : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    MenuScene Getinventory;
    public GameObject ItemShop;
    void Start()
    {
        Getinventory = FindFirstObjectByType<MenuScene>(FindObjectsInactive.Include);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void PurchaseItem(int i)
    {
        if (i == 1)
        {
            ImpactButton();
        }
        else if (i == 2)
        {

        }
        else if (i == 3)
        {

        }
        else if (i == 4)
        {

        }
        else if (i == 5)
        {

        }
        else if (i==6)
        {

        }
        else if (i==7)
        {

        }
        else if (i==8)
        {

        }
    }
    public void AccessItemsShop()
    {
        gameObject.SetActive(false);
        ItemShop.SetActive(true);
    }
    private void ImpactButton()
    {
        for (int p = 0; p < Getinventory.weaponslots.Length; p++)
        {
            if (Getinventory.weaponslots[p].hasbeenused == false)
            {
                Getinventory.weaponslots[p].btn.image.color = Color.green;
                Getinventory.weaponslots[p].hasbeenused = true;
                break;
            }
        }
    }
}
