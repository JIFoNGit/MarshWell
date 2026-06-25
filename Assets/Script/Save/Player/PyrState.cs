
using System;
using UnityEngine;

[System.Serializable]
public class PyrState
{
    [SerializeField] private float HP = 40f;
    public event Action<float> HpChanged;


    public float hp { get => HP; set
        {
            HP = Mathf.Max(0, value);
            HpChanged?.Invoke(HP);
        } }




    public int RespPointID { get; private set; } = 0;
             

    public void setRespPointID(int respPointID)
    {
        RespPointID = respPointID;
    }

    public void LoadForm(PlayerSaveData data)
    {
        setRespPointID(data.RespPointID);
    }
}
