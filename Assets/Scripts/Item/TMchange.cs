using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TMchange : MonoBehaviour
{
    // Start is called before the first frame update
    TextMeshProUGUI itemText;
    static string str="FREEZE";
    void Start()
    {
        itemText = GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    void Update()
    {
        itemText.text=str;
    }
    public static void changeText(string all, int inputted, string color){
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
}
