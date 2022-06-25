using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ControllerConnecting : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //spaceが押されたら、sceneがConnectingFailedに変更される。
        if(Input.GetKey(KeyCode.Space)){
            SceneManager.LoadScene("ConnectingFailed");
        }
    }
}
