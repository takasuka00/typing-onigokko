using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TMchange : MonoBehaviour
{
    // Start is called before the first frame update
    TextMeshProUGUI itemText;
    static string str="FREEZE";
    static bool isVisible=true;
    private static bool isActivate=true;
    void Start()
    {
        itemText = GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    void Update()
    {
        itemText.text=str;
        if(!isVisible){
            itemText.enabled=false;
        }
    }
    // MonoBehaviour あるとnew演算子で警告でるからstatic関数->static変数-> Updateでstatic変数の変化に気づくという形で
    public static void changeText(string all, int inputted, string color){
        if(!isActivate)return;
        string displayColor="<color="+color+">", displayVanila="";
        for (int i = 0; i < inputted; i++)
        {
            displayColor+=all[i];
        }
        displayColor+="</color>";
        for (int i = inputted; i < all.Length; i++)
        {
            displayColor+=all[i];
        }
        str=(displayColor+displayVanila);
    }
    public static void setInvsible(){
        isVisible=false;
        isActivate=false;
    }
}
