using System.Collections.Generic;
using UnityEngine;
//using System;

public class BattleAudio : MonoBehaviour
{
    public AudioClip audioClip,audioClip2,audioClip3,audioClip4,audioClip5;
    AudioSource audioSource,audioSource2,audioSource3,audioSource4,audioSource5;
    // Start is called before the first frame update
    int x;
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

        x=Random.Range(1,6);

    }

    // Update is called once per frame
    void Update()
    {
        if(!audioSource.isPlaying&&!audioSource2.isPlaying&&!audioSource3.isPlaying&&!audioSource4.isPlaying&&!audioSource5.isPlaying){
            switch(x){
            case 1:
                audioSource.PlayOneShot( audioClip );
                break;
            case 2:
                audioSource2.PlayOneShot( audioClip2 );
                break;
            case 3:
                audioSource3.PlayOneShot( audioClip3 );
                break;
            case 4:
                audioSource4.PlayOneShot( audioClip4 );
                break;
            case 5:
                audioSource5.PlayOneShot( audioClip5 );
                break;
        }
        }
    }
}
