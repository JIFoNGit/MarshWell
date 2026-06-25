using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Resp_Manger : MonoBehaviour
{
    public static Resp_Manger Instance;

    [SerializeField]private Dictionary<int, RespawnPoint> RespBook;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        RespBook = new Dictionary<int, RespawnPoint>();
    }



    [SerializeField] RespawnPoint OriginRespawn;
    private RespawnPoint currentRespawn;



    public event Action RespownActicated;

    public void SetCurrentRespawn(int ID)  //switch Respawn light
    {
        if(currentRespawn != null)
        {
            currentRespawn.InactivateRespawnPoint();
        }
        
        currentRespawn = RespBook[ID];
        currentRespawn.ActivateRespawnPoint();
        RespownActicated?.Invoke();
    }



    public Vector3 GetRespawnPosition()
    {
        if (currentRespawn != null) return currentRespawn.GetPositon();
        else if(OriginRespawn!=null) return OriginRespawn.GetPositon();
        else return Vector3.zero;
    }

    public int GetRespID()
    {
        return currentRespawn.ID;
    }

    public RespawnPoint GetResPoi(int ID)
    {
        //return RespBook[ID];
        if (RespBook.TryGetValue(ID, out RespawnPoint poi)) return poi;

        Debug.LogError("ID:" + ID + "not found");
        return null;

    }

    public void RegisterPoint(RespawnPoint point)
    {
        RespBook.Add(point.ID, point);
    }
}
