using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Drop_Base 
{
    public ItemData item;
    public int Drop_amount;

}


[CreateAssetMenu(menuName ="Drop Table")]
public class DropItemMenu : ScriptableObject
{
    public List<Drop_Base> items;
}