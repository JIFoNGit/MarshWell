using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemPickUp : MonoBehaviour
{
    
    [SerializeField]private ItemData item;
    private int amount=1;
   
    private void Start()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        
        if (collision.CompareTag("Player"))
        {
            Inventory_Manager.instance.Add_Item(item.Item_Name,amount);
            Destroy(gameObject);

        }
    }
}
