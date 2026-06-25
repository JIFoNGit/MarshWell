using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class UImanager : MonoBehaviour
{
    public static UImanager instance;


    public Slider HP_Bar;
    private PlayerController Player;

    [SerializeField] private TMP_Text potionText;


    private void Awake()
    {
        //if (instance == null)
        //{
        //    instance = this;
        //}
        //else
        //{
        //    Destroy(gameObject); // 防止場景中有多個 UIManager
        //}   
                
    }
    void Start()
    {
        Player = GameObject.FindWithTag("Player").GetComponent<PlayerController>();

        //Get HP Bar
        HP_Bar = transform.Find("HP").GetComponent<Slider>();

        Player.Pyr_Attribute.potionChanged += UpdatePotionUI;
        Player.Pyr_State.HpChanged += Update_HP;

        //Update_Max_HP();
        //Update_HP();

        UpdatePotionUI(Player.Pyr_Attribute.PotionCount);
        
    }

    void Update()
    {
        //Time.timeScale = 0.1f;
    }

    

    public void Update_HP(float hp)
    {
        HP_Bar.value = hp;
    }

    //public void Update_Max_HP()
    //{
    //    HP_Bar.maxValue = Player.getPyr_MaxHP();
    //    HP_Bar.value = Player.getCurrentHP();
    //}
    //public void UI_Full_HP()
    //{
    //    Player.Full_HP();
    //    HP_Bar.value = Player.getCurrentHP();
    //}


    private void UpdatePotionUI(int count)
    {
        potionText.text = count.ToString();
    }

    private void OnDestroy()
    {
        Player.Pyr_Attribute.potionChanged -= UpdatePotionUI;
    }
}
