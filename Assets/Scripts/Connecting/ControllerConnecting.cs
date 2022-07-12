using System.Collections;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using System.Net;
using System.Threading;

public class ControllerConnecting : MonoBehaviour
{
    // Start is called before the first frame update
    static public TeleCommunicator tc;
    public static TcpListener listener;
    bool canGoGame = false, isGoConnectFail = false;
    bool isNameOk = false;

    void Start()
    {
        TeleCommunicator.setHostName();
        Debug.Log(TeleCommunicator.hostName);
        Task.Run(() =>
        {
            Debug.Log("スレッドOK in task");
            try // すでにサーバ側が存在していたらそこに接続
            {
                var client = new TcpClient(TeleCommunicator.hostName, TeleCommunicator.portNum);
                tc = new TeleCommunicator(client.GetStream());
                Debug.Log("succes connection as client");

                StgElm[] partName = { StgElm.Fugitive, StgElm.Orga };
                System.Random r = new System.Random();
                tc.part = partName[r.Next(0, 2)];
                tc.Write(name + "," + tc.part);

                Task.Run(() =>
                    {
                        TeleCommunicator.opponent = tc.Read();
                        isNameOk = true;
                    });
                Thread.Sleep(3000);
                canGoGame = true;
            }
            catch (Exception e) // まだサーバがなければ自分でサーバを作って待つ。
            {
                // Debug.Log(e.ToString());
                Console.WriteLine("既存サーバがないので、サーバを立ち上げます。");
                Debug.Log("connection refused error is OK");
                Debug.Log("making server and wating client...");
                listener = new TcpListener(IPAddress.Any, TeleCommunicator.portNum);
                try
                {
                    listener.Start();
                    TcpClient client = listener.AcceptTcpClient();
                    Debug.Log("succes connection as server");
                    tc = new TeleCommunicator(client.GetStream());

                    System.Random r = new System.Random();
                    tc.part = r.Next(0, 2) == 0 ? StgElm.Fugitive : StgElm.Orga;
                    tc.Write(TeleCommunicator.name + tc.part);
                    Task.Run(() =>
                    {
                        TeleCommunicator.opponent = tc.Read();
                        isNameOk = true;
                    });
                    canGoGame = true;
                }
                catch (Exception e2)
                {
                    Debug.Log("通信の予期せぬエラー");
                    Debug.Log(e2.ToString());
                    listener.Stop();
                    isGoConnectFail = true;
                }
            }
        });
        Debug.Log("スレッドOK");
    }

    void Update()
    {
        if (canGoGame && isNameOk)
        {
            Debug.Log("opponent name is " + TeleCommunicator.opponent);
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
            listener.Stop();
        }
        else if (Input.GetKey(KeyCode.A))// デバッグ用 aを押したら通信相手がいなくてもGameシーンに遷移する
        {
            TeleCommunicator.isGameDebugInput = true;
            SceneManager.LoadScene("Game");
        }
    }
    private void OnDestroy()
    {
        listener.Stop();
    }
    private void OnApplicationQuit()
    {
        Debug.Log("通信終わり");
        listener.Stop();
    }

}
