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

    public AudioClip audioClip;
    AudioSource audioSource;

    public void OnClick()
    {
        string name = inputField.GetComponent<TMP_InputField>().text;
        audioSource = gameObject.GetComponent<AudioSource>();
        audioSource.clip = audioClip;

        if(name==""){
                    obj.SetActive(true);
        } else {
            TeleCommunicator.name=name;
            audioSource.PlayOneShot( audioClip );
            SceneManager.LoadScene("ConnectingScene");
        }
    }
}
