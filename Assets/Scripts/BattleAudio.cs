using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//using System;

public class BattleAudio : MonoBehaviour
{
    public AudioClip audioClip,audioClip2,audioClip3,audioClip4,audioClip5;
    AudioSource audioSource,audioSource2,audioSource3,audioSource4,audioSource5;
    // Start is called before the first frame update
    void Start()
    {
        audioSource = gameObject.GetComponent<AudioSource>();
        audioSource2 = gameObject.GetComponent<AudioSource>();
        audioSource3 = gameObject.GetComponent<AudioSource>();
        audioSource4 = gameObject.GetComponent<AudioSource>();
        audioSource5 = gameObject.GetComponent<AudioSource>();
        
        audioSource.clip = audioClip;
        audioSource2.clip = audioClip2;
        audioSource3.clip = audioClip3;
        audioSource4.clip = audioClip4;
        audioSource5.clip = audioClip5;

        int x=Random.Range(1,6);
        switch(x){
            case 1:
                audioSource.PlayOneShot( audioClip );
                break;
            case 2:
                audioSource.PlayOneShot( audioClip2 );
                break;
            case 3:
                audioSource.PlayOneShot( audioClip3 );
                break;
            case 4:
                audioSource.PlayOneShot( audioClip4 );
                break;
            case 5:
                audioSource.PlayOneShot( audioClip5 );
                break;
            deault:
                break;
        }

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
