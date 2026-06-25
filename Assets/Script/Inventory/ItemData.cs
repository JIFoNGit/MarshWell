using System.Collections;
using System.Collections.Generic;
using UnityEngine;




[CreateAssetMenu(menuName = "Inventory/Item")]
public class ItemData : ScriptableObject
{
    public string Item_Name;
    public Sprite Image;
    public GameObject prefab;
    
   
}
