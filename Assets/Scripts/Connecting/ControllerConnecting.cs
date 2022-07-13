using System.Collections;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using System.Net;
using System.Threading;
using System.Text;

public class ControllerConnecting : MonoBehaviour
{
    // Start is called before the first frame update
    static public TeleCommunicator tc;
    bool canGoGame = false, isGoConnectFail = false;
    bool isNameOk = false;

    void Start()
    {
        Task.Run(() =>
        {
            Debug.Log("スレッドOK in task");
            tc = new TeleCommunicator();
            string tmp;
            if(tc.tryConnect()){
                tmp = tc.Read();   
                Debug.Log("name is " + TeleCommunicator.opponent);
                isNameOk= canGoGame = true;
            }
        });
    }

    void Update()
    {
        if (canGoGame && isNameOk)
        {
            TeleCommunicator.isGameDebugInput = false;
            SceneManager.LoadScene("Game");
        }
        else if (isGoConnectFail)
        {
            SceneManager.LoadScene("ConnectingFailed");
        }
        //spaceが押されたら、sceneがConnectingFailedに変更される。
        if (Input.GetKey(KeyCode.Space))
        {
            SceneManager.LoadScene("ConnectingFailed");
            tc.endSocket();
        }
        else if (Input.GetKey(KeyCode.A))// デバッグ用 aを押したら通信相手がいなくてもGameシーンに遷移する
        {
            TeleCommunicator.isGameDebugInput = true;
            SceneManager.LoadScene("Game");
        }
    }
    private void OnDestroy()
    {

    }
    private void OnApplicationQuit()
    {
        Debug.Log("通信終わり");
        // ソケットを終了
        tc.endSocket();
    }

}
