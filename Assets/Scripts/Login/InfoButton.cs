using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Threading;

public class InfoButton : MonoBehaviour
{
    [SerializeField] public GameObject obj;
    public AudioClip audioClip;
    AudioSource audioSource;

    void Start() {
    audioSource = gameObject.GetComponent<AudioSource>();
    audioSource.clip = audioClip;
}


    public void OnClick()
    {
    // obj = GameObject.Find("Information");
        audioSource.PlayOneShot( audioClip );
        obj.SetActive(true);
        //Thread.Sleep(100);
    }
}
