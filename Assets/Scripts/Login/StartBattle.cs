using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Threading;
using System.IO;

public class StartBattle : MonoBehaviour
{
    public TMP_InputField inputField,IPField;
    [SerializeField] public GameObject obj;

    public AudioClip audioClip,audioClip2;
    AudioSource audioSource,audioSource2;

    string ip_text;

    /*
    public GameObject fadeObject;
    FadeController fadeController;
    */

    private void Start()
    {
        audioSource = gameObject.GetComponent<AudioSource>();
        audioSource2 = gameObject.GetComponent<AudioSource>();
        audioSource.clip = audioClip;
        audioSource2.clip = audioClip2;
        inputField.Select();
        ip_text= File.ReadAllLines("ip_text.txt")[0];
        IPField.GetComponent<TMP_InputField>().text=ip_text;
    }

    

    private void Update () {
    if (Input.GetKey(KeyCode.Return)) {
        // Torigger
        /*
        string name = inputField.GetComponent<TMP_InputField>().text;
        ip_text = IPField.GetComponent<TMP_InputField>().text;
        */
        
        ChangeScene();
/*
        if (name == "")
        {
            audioSource.PlayOneShot( audioClip2 );
            obj.SetActive(true);
            inputField.Select();
        }
        else
        {
            audioSource.PlayOneShot( audioClip );
            TeleCommunicator.name = name;
            SceneManager.LoadScene ("ConnectingScene");
        }
        */
    }else if(Input.GetKey(KeyCode.Tab)){
        string name = inputField.GetComponent<TMP_InputField>().text;
        if (name == "")
        {
            audioSource.PlayOneShot( audioClip2 );
            obj.SetActive(true);
            inputField.Select();
        }
        else
        {
            TeleCommunicator.isDebugMode=true;
            audioSource.PlayOneShot( audioClip );
            TeleCommunicator.name = name;
            SceneManager.LoadScene ("ConnectingScene");
        }
    }
    }

    void OnClick()
    {
        ChangeScene();
    }

    void ChangeScene(){
        string name = inputField.GetComponent<TMP_InputField>().text;
        ip_text = IPField.GetComponent<TMP_InputField>().text;
        //fadeController = fadeObject.GetComponent<FadeController>();

        if (name == "")
        {
            audioSource.PlayOneShot( audioClip2 );
            obj.SetActive(true);
            inputField.Select();
        }
        else
        {
            //fadeController.isFadeOut=true;
            audioSource.PlayOneShot( audioClip );
            File.WriteAllText("ip_text.txt", ip_text);
            TeleCommunicator.name = name;
            if(ip_text==""){
                TeleCommunicator.asServer=true;
            }
            SceneManager.LoadScene ("ConnectingScene");
            //SceneManager.LoadScene("ConnectingScene");
        }
    }
}
