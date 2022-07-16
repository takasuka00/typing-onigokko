using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Threading;

public class StartBattle : MonoBehaviour
{
    public TMP_InputField inputField;
    [SerializeField] public GameObject obj;

    public AudioClip audioClip,audioClip2;
    AudioSource audioSource,audioSource2;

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
    }

    private void Update () {
    if (Input.GetKey(KeyCode.Return)) {
        // Torigger
        string name = inputField.GetComponent<TMP_InputField>().text;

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
            SceneManager.LoadScene("ConnectingScene");
        }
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
            SceneManager.LoadScene("ConnectingScene");
        }
    }

    void OnClick()
    {
        ChangeScene();
    }

    void ChangeScene(){
        string name = inputField.GetComponent<TMP_InputField>().text;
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
            TeleCommunicator.name = name;
            FadeManager.Instance.LoadScene ("ConnectingScene", 0.5f);
            //SceneManager.LoadScene("ConnectingScene");
        }
    }
    }
}
