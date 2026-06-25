using System;
using UnityEngine;

[System.Serializable]
public class PyrAttribute
{
    [SerializeField] private float maxHP = 40f;
    [SerializeField] private float atkPower = 4f;
    [SerializeField] private float runSpeed=4f;
    [SerializeField] private float jumpForce=8f;
    [SerializeField] private float knockBackForce =.5f;
    [SerializeField] private int potionMax = 5;
    [SerializeField] private int potionCount= 5;
    [SerializeField] private float potionRecover= 2;



    public float RunSpeed { get => runSpeed; set => runSpeed = Mathf.Max(0, value); }
    public float JumpForce { get => jumpForce; set => jumpForce = Mathf.Max(0, value); }
    public float KnockBackForce { get => knockBackForce; set => knockBackForce = Mathf.Max(0, value); }
    public float AtkPower { get => atkPower; set => atkPower = Mathf.Max(0, value); }
    public float PotionRecover { get => potionRecover; set => potionRecover = Mathf.Max(0, value); }
    public int PotionMax { get => potionMax; set => potionMax = Mathf.Max(0, value); }

    public float MaxHP { get => maxHP; }
    public void SetMaxHP(float value)
    {
        maxHP = Mathf.Max(0, value);
        
    }


    public event Action<int> potionChanged;
    public int PotionCount { get => potionCount; }
    public void FullPoiton()
    {
        potionCount = potionMax;
        potionChanged?.Invoke(potionCount);
    }
    
    public void AddPotion(int amount)
    {
        potionCount = Mathf.Clamp(potionCount + amount, 0, 99);
        potionChanged?.Invoke(potionCount);
    }


    public void ConsumePotion()
    {
        potionCount = Mathf.Max(0, potionCount - 1);
        potionChanged?.Invoke(potionCount);
    }

    public void LoadFrom(PlayerSaveData data)
    {
        SetMaxHP(data.maxHP);
        AtkPower = data.AtkPower;
        RunSpeed = data.runSpeed;
        JumpForce = data.jumpForce;
        KnockBackForce = data.knockBackForce;
        PotionMax = data.potionMax;
        PotionRecover = data.potionRecover;
    }


}