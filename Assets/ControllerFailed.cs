using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ControllerFailed : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //spaceが押されたら、sceneがConnectingSceneに変更される。
        if(Input.GetKey(KeyCode.Space)){
            SceneManager.LoadScene("ConnectingScene");
        }
    }
}
