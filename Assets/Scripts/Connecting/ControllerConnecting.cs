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
    TcpListener listener;
    bool isGoGame = false, isGoConnectFail = false;
    bool isNameOk = false;

    void Start()
    {
        Task.Run(() =>
        {
            try // すでにサーバ側が存在していたらそこに接続
            {
                var client = new TcpClient(TeleCommunicator.hostName, TeleCommunicator.portNum);
                tc = new TeleCommunicator(client.GetStream());
                tc.Write(TeleCommunicator.name);
                Debug.Log("succes connection as client");
                // SceneManager.LoadScene("Game");
                Task.Run(() =>
                {
                    TeleCommunicator.opponent = tc.Read();
                    isNameOk = true;
                });
                Thread.Sleep(3000);
                isGoGame = true;
            }
            catch (Exception e) // まだサーバがなければ自分でサーバを作って待つ。
            {
                Debug.Log(e.ToString());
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
                    tc.Write(TeleCommunicator.name);
                    // SceneManager.LoadScene("Game"); これはエラー.メインスレッドから以外だとUnity関連メソッドは使えないみたい
                    Task.Run(() =>
                    {
                        TeleCommunicator.opponent = tc.Read();
                        isNameOk = true;
                    });
                    isGoGame = true;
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

    // Update is called once per frame
    void Update()
    {
        if (isGoGame && isNameOk)
        {
            Debug.Log("opponent name is "+TeleCommunicator.opponent);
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
            TeleCommunicator.isGameDebugInput=true;
            SceneManager.LoadScene("Game");
        }
    }
}
