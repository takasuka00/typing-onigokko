using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Threading;
using TMPro;

public class InfoCloseButton : MonoBehaviour
{
    [SerializeField] public GameObject obj;
    public TMP_InputField inputField;
    public AudioClip audioClip;
    AudioSource audioSource;

void Start() {
    audioSource = gameObject.GetComponent<AudioSource>();
    audioSource.clip = audioClip;
}
    public void OnClick()
    {
        inputField.Select();
        audioSource.PlayOneShot( audioClip );
        Thread.Sleep(200);
        obj.SetActive(false);
    }
}
