using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Net;
using System.Threading.Tasks;
using Random = System.Random;

// server役の時 自分の名前, 相手の役職で送る。
public class TeleCommunicator
{
    public static bool allThreadbreak = false;
    public static bool isDebugMode = false;
    public static bool asServer=false;
    // IPHostEntry ipHostInfo = Dns.GetHostEntry(Dns.GetHostName());
    IPHostEntry ipHostInfo;
    IPAddress ipAddress;
    IPEndPoint remoteEP;
    public Socket socket;

    public static string name = "me", opponent = "相手";
    public StgElm part;
    bool isConnectOk = false;
    public bool tryConnect()
    {
        if (isDebugMode)
        {
            Debug.Log("Now DebugMode, No communication");
            string x = ReadDebug();
            string[] strs = x.Split(',');
            opponent = strs[0];
            part = (strs[1] == "Fugitive" ? StgElm.Orga : StgElm.Fugitive);
            GameScript.operationUnit = part;
            Write(name + "," + part);
            Debug.Log("You are " + part + " and opponent name is " + opponent);
            Thread.Sleep(2000);
            return true;
        }
        // 接続する。失敗するとエラーで落ち、サーバ側として機能
        try // as client
        {
            if(asServer){
                Debug.Log("go server work");
                throw new SocketException();
            }
            string ipAddressString = File.ReadAllLines("ip_text.txt")[0];
            Debug.Log("try connecting " + ipAddressString);
            ipHostInfo = Dns.GetHostEntry(ipAddressString);
            ipAddress = ipHostInfo.AddressList[0];
            remoteEP = new IPEndPoint(ipAddress, 11000);
            socket = new Socket(ipAddress.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
            
            timeOut();
            Debug.Log("connecting... ");
            socket.Connect(remoteEP);
            isConnectOk = true;
            Debug.Log("succes connection as client");

            string x = Read();
            Debug.Log(x);
            string[] strs = x.Split(',');
            opponent = strs[0];
            part = (strs[1] == "Fugitive" ? StgElm.Fugitive : StgElm.Orga);
            Write(name + "," + part);
            GameScript.fieldNum = int.Parse(strs[2]);
            GameScript.operationUnit = part;
            Debug.Log("You are " + part + " and opponent name is " + opponent);
            return true;

        }
        catch (SocketException se) // as server
        {
            isConnectOk = true;
            try
            {
                Console.WriteLine("既存サーバがないので、サーバを立ち上げます。");
                Debug.Log(se.ToString());
                Debug.Log("making server and wating client...");
                // ipHostInfo = Dns.GetHostEntry("127.0.0.1");
                ipHostInfo = Dns.GetHostEntry(Dns.GetHostName());
                ipAddress = ipHostInfo.AddressList[0];
                // remoteEP = new IPEndPoint(ipAddress, 11000);
                foreach (var ip in ipHostInfo.AddressList)
                {
                    if (ip.AddressFamily == AddressFamily.InterNetwork)
                    {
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

                StgElm oppPart = getOpponentPartAndSetMyPart();
                Random r = new Random();
                GameScript.fieldNum = r.Next(0,GameScript.NumOfField);
                Write(name + "," + oppPart + "," + GameScript.fieldNum);
                string x = Read();
                string[] strs = x.Split(',');
                opponent = strs[0];
                GameScript.operationUnit = part;
                
                Debug.Log("You are " + part + " and opponent name is " + opponent);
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
    private void timeOut()
    {
        Task.Run(() =>
        {
            Thread.Sleep(3000);
            if (!isConnectOk)
            {
                throw new SocketException();
            }
        });
    }
    private StgElm getOpponentPartAndSetMyPart()
    {
        System.Random r = new System.Random();
        part = r.Next(0, 2) == 0 ? StgElm.Fugitive : StgElm.Orga;
        StgElm oppPart = part == StgElm.Fugitive ? StgElm.Orga : StgElm.Fugitive;
        return oppPart;
    }

    public void endSocket()
    {
        // ソケットの終了
        socket.Shutdown(SocketShutdown.Both);
        socket.Close();
    }
    public void Write(string str)
    {
        if (isDebugMode)
        {
            // Debug.Log("DebugMode is true");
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
            string data = "";
            while (!allThreadbreak)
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
    public void interpret(ref int x, ref int y, ref GameScript gameScript)
    {
        if (!isDebugMode)
        {
            string tmp;
            tmp = Read();
            Debug.Log(tmp);
            try
            {
                var strings = tmp.Split(',');
                // int p = int.Parse(strings[0]);
                Debug.Log(strings);

                if (strings[0] == "Freeze")
                {
                    GameScript.isPlayerFreezed = true;
                    Debug.Log("opponent orga have used FREEZE");
                    gameScript.RecoverFreeze();
                }
                else
                {
                    x = int.Parse(strings[0]);
                    y = int.Parse(strings[1]);
                }
            }
            catch (Exception ex)
            {
                Debug.Log(tmp+": Received String Error, Can't Split or parse int");
                Debug.Log(ex.ToString());
            }
        }
        else
        {
            string tmp;
            tmp = ReadDebug();
            var strings = tmp.Split(',');
            int p = int.Parse(strings[0]);
            if (p == (int)ConstProtcol.Freeze)
            {
                GameScript.isPlayerFreezed = true;
            }
            else if (p == (int)ConstProtcol.end)
            {

            }
            else
            {
                x += int.Parse(strings[0]);
                y += int.Parse(strings[1]);
            }
        }

    }

    /* debug */
    private static String[] debugInput = { "1,0", "0,1", "-1,0", "0,-1" };
    private static int di = 0;
    private static bool isFirstRead = true;
    private static int cnt = 0;
    public string ReadDebug()
    {
        cnt++;
        System.Random r = new System.Random();
        if (isFirstRead)
        {
            isFirstRead = false;
            if (r.Next(0, 2) == 0)
                return "Debugger,Orga";
            else
                return "Debugger,Fugitive";
        }
        else if (cnt == 15000 && part == StgElm.Fugitive)
        {
            return (int)ConstProtcol.Freeze + ",9";
        }
        Thread.Sleep(10);
        di = r.Next(0, debugInput.Length);
        String ret = debugInput[di];
        return ret;
    }
}

public enum ConstProtcol
{
    end = 800,
    Freeze = 600,
    Bind = 700,
    Dispel = 800,

}