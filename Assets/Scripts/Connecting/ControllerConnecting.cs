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
            if (tc.tryConnect())
            {
                isNameOk = canGoGame = true;
            }
            else
            {
                Debug.Log("socket error tc.tryConnect()");
            }
        });
    }

    void Update()
    {
        if (canGoGame && isNameOk)
        {
            TeleCommunicator.isGameDebugInput = false;
            FadeManager.Instance.LoadScene("Game",0.5f);
        }
        else if (isGoConnectFail)
        {
            FadeManager.Instance.LoadScene("ConnectingFailed",0.5f);
        }
        //spaceが押されたら、sceneがConnectingFailedに変更される。
        if (Input.GetKey(KeyCode.Space))
        {
            FadeManager.Instance.LoadScene("ConnectingFailed",0.5f);
            tc.endSocket();
        }
        else if (Input.GetKey(KeyCode.A))// デバッグ用 aを押したら通信相手がいなくてもGameシーンに遷移する
        {
            TeleCommunicator.isGameDebugInput = true;
            FadeManager.Instance.LoadScene("Game",0.5f);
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
