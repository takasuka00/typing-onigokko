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
    // IPHostEntry ipHostInfo = Dns.GetHostEntry(Dns.GetHostName());
    IPHostEntry ipHostInfo;
    IPAddress ipAddress;
    IPEndPoint remoteEP;
    public Socket socket;

    public const int portNum = 1333;
    public static string hostName = "localhost";
    public static string name = "自分", opponent = "相手";
    public StgElm part;
    NetworkStream ns;


    public TeleCommunicator()
    {
        ipHostInfo = Dns.GetHostEntry("127.0.0.1");
        // ipHostInfo = Dns.GetHostEntry(Dns.GetHostName());
        ipAddress = ipHostInfo.AddressList[0];
        remoteEP = new IPEndPoint(ipAddress, 11000);
    }
    public void tryConnect()
    {
        // 接続する。失敗するとエラーで落ち、サーバ側として機能
        try // as client
        {
            socket.Connect(remoteEP);
            socket = new Socket(ipAddress.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
            Debug.Log("succes connection as client");
        }
        catch (SocketException e) // as server
        {
            try
            {
                Debug.Log(e.ToString());
                Console.WriteLine("既存サーバがないので、サーバを立ち上げます。");
                Debug.Log("making server and wating client...");
                // ソケットの作成
                Socket listener = new Socket(ipAddress.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
                // 通信の受け入れ準備
                IPEndPoint localEndPoint = new IPEndPoint(ipAddress, 11000);
                listener.Bind(localEndPoint);
                listener.Listen(10);
                // 通信の確立
                socket = listener.Accept();
                Debug.Log("succes connection as server");

            }
            catch (Exception ex)
            {
                Debug.Log("予期せぬエラー" + ex.ToString());
            }
        }
    }
    int decidePart(){
        System.Random r = new System.Random();
        return r.Next(0,2);
    }
    public void endSocket()
    {
        // ソケットの終了
        socket.Shutdown(SocketShutdown.Both);
        socket.Close();
    }
    public void Write(string str)
    {
        try
        {
            byte[] message = Encoding.UTF8.GetBytes(str);
            socket.Send(message);
        }
        catch (Exception e)
        {
            Console.WriteLine(e.ToString());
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
    public static bool isGameDebugInput = true;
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
    private static string fileName = "receiveLog.txt";
    private static bool isFirst = true;
    private static int preX, preY;
    public static void WriteDebug(int x, int y)
    {
        if (isFirst)
        {
            File.WriteAllText(fileName, name + " -> " + opponent + ": " + x + ", " + y + "\n");
            isFirst = false;
        }
        else
        {
            if (!(preX == x && preY == y))
            {
                File.AppendAllText(fileName, name + " -> " + opponent + ": " + x + ", " + y + "\n");
                preX = x; preY = y;
            }

        }
    }
}

public enum ConstProtcol
{
    end = 800,
    Freeze = 600,

}