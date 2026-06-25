using Mono.Cecil;
using System.IO;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance;

    private PlayerController Player;
    private PlayerSaveData Player_Data;


    private string Save_path_PD;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        Player = FindAnyObjectByType<PlayerController>();
        Save_path_PD = Application.persistentDataPath + "/Player_Data.json";
    }

    


    
    
    public void saveData()
    {
        if(Player == null) return;
        Player.Pyr_State.setRespPointID(Resp_Manger.Instance.GetRespID());
        Player_Data = Player.Save_Player();
        Debug.Log("save" + Save_path_PD);

        string json =JsonUtility.ToJson(Player_Data,true);
        File.WriteAllText(Save_path_PD, json);


    }

    public void LoadPlayer()
    {
        if (!File.Exists(Save_path_PD)) 
        {
            Debug.Log("file missing");
            PlayerSaveData newData = Player.Save_Player();
            string newjson = JsonUtility.ToJson(newData, true);
            File.WriteAllText(Save_path_PD, newjson);

            return;
        }

        string json=File.ReadAllText(Save_path_PD);
        PlayerSaveData data=JsonUtility.FromJson<PlayerSaveData>(json);

        Player.Load_Player(data);
    }


}
