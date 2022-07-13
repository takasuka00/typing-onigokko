using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class name : MonoBehaviour
{
    TextMeshProUGUI itemText;
    void Start()
    {
        itemText = GetComponent<TextMeshProUGUI>();
        itemText.text=TeleCommunicator.name;
        Debug.Log(itemText.text);
        Debug.Log(TeleCommunicator.name+"TC name");
    }

    // Update is called once per frame
    void Update()
    {
    }

}
