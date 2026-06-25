using UnityEngine;

public class MonsterRespawn : MonoBehaviour
{
    public GameObject MonsterPrefab;
    private GameObject Current_Mon;

    [SerializeField] private Transform Start_poi;
    [SerializeField] private Transform Final_poi;

    private void Awake()
    {
        MonsterManager.Instance.RegisterPoint(this);
        
    }



    public void Monster_Respawn() 
    {
        if (Current_Mon != null) Destroy(Current_Mon);


        if (MonsterPrefab != null) Current_Mon = Instantiate(MonsterPrefab, transform.position, Quaternion.identity);

        if (Current_Mon.TryGetComponent<Enemy_Base>(out var Mon))
        {
            if (this.Start_poi != null) Mon.Start_poi = this.Start_poi;
            else Mon.Start_poi = this.transform;

            if (this.Final_poi!=null) Mon.final_poi = this.Final_poi;
            else Mon.final_poi= this.transform;
        }


    }


    
}
