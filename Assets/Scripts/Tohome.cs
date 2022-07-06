using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.ScecneManagement;

public class Tohome : MonoBehaviour
{
    public void OnClick()
    {
        ScecneManager.LoadScene("Login");
    }
}
