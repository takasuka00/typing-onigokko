using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InfoCloseButton : MonoBehaviour
{
    [SerializeField] public GameObject obj;

    public void OnClick()
    {
        obj.SetActive(false);
    }
}
