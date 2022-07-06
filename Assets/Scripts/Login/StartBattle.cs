using System.Collections;
using System.Collections.Generic;
using TMPro;
//using TMPro.EditorUtilities;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class StartBattle : MonoBehaviour
{
    public TMP_InputField inputField;
    [SerializeField] public GameObject obj;

    public void OnClick()
    {
        string name = inputField.GetComponent<TMP_InputField>().text;

        if(name==""){
                    obj.SetActive(true);
        } else {
            TeleCommunicator.name=name;
            SceneManager.LoadScene("ConnectingScene");
        }
    }
}
