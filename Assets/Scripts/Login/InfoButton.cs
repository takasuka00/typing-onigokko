using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InfoButton : MonoBehaviour
{
    [SerializeField] public GameObject obj;

    public void OnClick()
    {
    // obj = GameObject.Find("Information");
        obj.SetActive(true);
    }
}
