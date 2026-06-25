using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Inventory_Manager : MonoBehaviour
{

    public static Inventory_Manager instance;



    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
           
        }
        else
        {
            Destroy(gameObject); // 防止場景中有多個 Inventory_Manager
        }
    }





    private Dictionary<string,int> inventory = new Dictionary<string,int>();
    
    public void Add_Item(string item_name,int amount = 1)
    {
        if (inventory.ContainsKey(item_name))
        {
            inventory[item_name] += amount;
            return;
        }

        inventory[item_name] = amount;
    }

    public int Get_ItemCount(string item_name) 
    { 
        return inventory.ContainsKey(item_name)?inventory[item_name]:0; 
    }


}
