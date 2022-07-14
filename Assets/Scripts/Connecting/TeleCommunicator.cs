using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Net;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;

public class TeleCommunicator
{
    public static bool allThreadbreak=false; 
    // IPHostEntry ipHostInfo = Dns.GetHostEntry(Dns.GetHostName());
    IPHostEntry ipHostInfo;
    IPAddress ipAddress;
    IPEndPoint remoteEP;
    public Socket socket;

    public static string name = "me", opponent = "相手";
    public StgElm part;
    bool isServer=false;
    public bool tryConnect()
    {
        // 接続する。失敗するとエラーで落ち、サーバ側として機能
        try // as client
        {
            string ipAddressString = File.ReadAllLines("ip_text.txt")[0];
            Debug.Log("try connecting " + ipAddressString);
            ipHostInfo = Dns.GetHostEntry(ipAddressString);
            ipAddress = ipHostInfo.AddressList[0];
            remoteEP = new IPEndPoint(ipAddress, 11000);

            socket = new Socket(ipAddress.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
            // Task.Run(()=>{
            //     Thread.Sleep(30);
            //     if(!isServer){
                    
            //         throw new SocketException();
            //     }
            // });
            socket.Connect(remoteEP);
            Debug.Log("succes connection as client");

            string x = Read();
            string[] strs = x.Split(',');
            opponent = strs[0];
            part = (strs[1] == "Fugitive" ? StgElm.Fugitive : StgElm.Orga);
            Write(name + "," + part);
            GameScript.operationUnit = part;
            Debug.Log("You are "+part + " and opponent name is "+ opponent);
            return true;

        }
        catch (SocketException ) // as server
        {
            isServer=true;
            try
            {
                // Debug.Log(e.ToString());
                Console.WriteLine("既存サーバがないので、サーバを立ち上げます。");
                Debug.Log("making server and wating client...");
                // ipHostInfo = Dns.GetHostEntry("127.0.0.1");
                ipHostInfo = Dns.GetHostEntry(Dns.GetHostName());
                ipAddress = ipHostInfo.AddressList[0];
                remoteEP = new IPEndPoint(ipAddress, 11000);
                foreach (var ip in ipHostInfo.AddressList)
                {
                    if (ip.AddressFamily == AddressFamily.InterNetwork)
                    {
                        Console.WriteLine("IP Address = " + ip.ToString());
                        Debug.Log("IP Address = " + ip.ToString());
                    }
                }
                // ソケットの作成
                socket = new Socket(ipAddress.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
                // 通信の受け入れ準備
                IPEndPoint localEndPoint = new IPEndPoint(ipAddress, 11000);
                socket.Bind(localEndPoint);
                socket.Listen(10);
                // 通信の確立
                socket = socket.Accept();
                Debug.Log("succes connection as server");

                System.Random r = new System.Random();
                part = r.Next(0, 2) == 0 ? StgElm.Fugitive : StgElm.Orga;
                StgElm oppPart=part==StgElm.Fugitive? StgElm.Orga: StgElm.Fugitive;
                Write(TeleCommunicator.name + "," + oppPart);
                string x = Read();
                string[] strs = x.Split(',');
                opponent = strs[0];
                Debug.Log("You are "+part + " and opponent name is "+ opponent);
                return true;
            }
            catch (Exception ex)
            {
                Debug.Log("予期せぬエラー" + ex.ToString());
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            Debug.Log(e.Message);
        }
        return false;
    }

    public void endSocket()
    {
        // ソケットの終了
        socket.Shutdown(SocketShutdown.Both);
        socket.Close();
    }
    public void Write(string str)
    {
        if (isGameDebugInput)
        {
            Debug.Log("DebugMode is true");
        }
        else
        {
            try
            {
                byte[] message = Encoding.UTF8.GetBytes(str);
                socket.Send(message);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
                Debug.Log(e.ToString());
                SceneManager.LoadScene("ConnectingFailed");
            }
        }
    }
    public string Read()
    {
        byte[] bytes = new byte[1024];
        try
        {
            string data;
            while (true)
            {
                int bytesRec = socket.Receive(bytes);
                data = Encoding.UTF8.GetString(bytes, 0, bytesRec);
                if (data.Length != 0) break;
            }
            return data;
        }
        catch (Exception e)
        {
            Console.WriteLine(e.ToString());
            return "00000000_ERROR";
        }
    }

    public bool isGameEnd = false;
    public static bool isGameDebugInput = false;
    private static String[] debugInput = { "1,0", "0,1", "-1,0", "0,-1" };
    private static int di = 0;
    public static string ReadDebug()
    {
        Thread.Sleep(10);
        System.Random r = new System.Random();
        di = r.Next(0, debugInput.Length);
        String ret = debugInput[di];
        return ret;
    }
}

public enum ConstProtcol
{
    end = 800,
    Freeze = 600,

}