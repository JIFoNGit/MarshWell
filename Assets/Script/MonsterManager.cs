using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterManager : MonoBehaviour
{
    public static MonsterManager Instance;
    [SerializeField] private List<MonsterRespawn> Respawn_Points = new List<MonsterRespawn>(); 


    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
        
    }

    private void Start()
    {
        RespawnAllMonsters();
    }



    public void RegisterPoint(MonsterRespawn point)
    {
        if (!Respawn_Points.Contains(point))
            Respawn_Points.Add(point);
    }

   
    public void UnregisterPoint(MonsterRespawn point) //for Boss
    {
        if (Respawn_Points.Contains(point))
            Respawn_Points.Remove(point);
    }

    
    public void RespawnAllMonsters()
    {
        foreach (var point in Respawn_Points)
        {
            point.Monster_Respawn();
        }
                
    }
}
