using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartBattle : MonoBehaviour
{
    public TMP_InputField inputField;
    [SerializeField] public GameObject obj;

    private void Start()
    {
        inputField.Select();
    }

    public void OnClick()
    {
        string name = inputField.GetComponent<TMP_InputField>().text;

        if (name == "")
        {
            obj.SetActive(true);
            inputField.Select();
        }
        else
        {
            TeleCommunicator.name = name;
            SceneManager.LoadScene("ConnectingScene");
        }
    }
}