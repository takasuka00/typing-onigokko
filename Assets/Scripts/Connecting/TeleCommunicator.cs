using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Net;

public class TeleCommunicator
{
    public const int portNum = 1333;
    public static string hostName="192.168.1.4";
    public static string name = "自分", opponent = "相手";
    public StgElm part;
    NetworkStream ns;

    public static void setHostName()
    {
        var host = Dns.GetHostEntry(Dns.GetHostName());
        foreach (var ip in host.AddressList)
        {
            if (ip.AddressFamily == AddressFamily.InterNetwork)
            {
                hostName = ip.ToString();
            }
        }
        if (hostName == null)
        {
            hostName = "localhost";
            Debug.Log("host is local host");
        }
    }
    public TeleCommunicator(NetworkStream NS)
    {
        ns = NS;
    }
    public void Write(string str)
    {
        try
        {
            byte[] bytes = Encoding.ASCII.GetBytes(str);
            ns?.Write(bytes, 0, bytes.Length);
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
            int tmp;
            while (true)
            {
                tmp = ns!.Read(bytes, 0, bytes.Length);
                if (tmp != 0) break;
            }
            return Encoding.ASCII.GetString(bytes, 0, tmp);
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