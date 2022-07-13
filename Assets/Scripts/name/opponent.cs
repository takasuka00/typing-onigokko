using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class opponent : MonoBehaviour
{
    TextMeshProUGUI itemText;
    void Start()
    {
        itemText = GetComponent<TextMeshProUGUI>();
        itemText.text=TeleCommunicator.opponent;
        Debug.Log(itemText.text);
    }

    // Update is called once per frame
    void Update()
    {
    }

}
