using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class RespawnPoint : Interaction_base
{
    [SerializeField] private Sprite inactiveSprite;
    [SerializeField] private Sprite activeSprite;
    [SerializeField] private SpriteRenderer CurrentImg;
    [SerializeField] private int RespawnID;
    public int ID => RespawnID;
    
    private void Awake()
    {
        InactivateRespawnPoint();
        Resp_Manger.Instance.RegisterPoint(this);
    }


    public override void Interaction_Funcion()
    {
        
        Resp_Manger.Instance.SetCurrentRespawn(this.ID);
        ActivateRespawnPoint();
        //UImanager.instance.UI_Full_HP();
        MonsterManager.Instance.RespawnAllMonsters();
        SaveManager.Instance.saveData();
    }


    public Vector3 GetPositon()
    {
        return transform.position;
    }

    public void ActivateRespawnPoint()
    {
        CurrentImg.sprite = activeSprite;
    }



    public void InactivateRespawnPoint()
    {
        CurrentImg.sprite = inactiveSprite;
    }



}
