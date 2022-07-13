using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartBattle : MonoBehaviour
{
    public TMP_InputField inputField;
    [SerializeField] public GameObject obj;

    public AudioClip audioClip,audioClip2;
    AudioSource audioSource,audioSource2;

    private void Start()
    {
        audioSource = gameObject.GetComponent<AudioSource>();
        audioSource2 = gameObject.GetComponent<AudioSource>();
        audioSource.clip = audioClip;
        audioSource2.clip = audioClip2;
        inputField.Select();
    }

    public void OnClick()
    {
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
    }
}