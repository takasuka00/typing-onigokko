using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;

public class TeleCommunicator
{
    public const int portNum = 1333;
    public const string hostName = "localhost";
    public static string name = "自分", opponent = "相手";

    public static bool isGameDebugInput = false;
    NetworkStream ns;
    public TeleCommunicator(NetworkStream NS)
    {
        ns = NS;
    }
    public void Write(string str)
    {
        try
        {
            byte[] bytes = Encoding.ASCII.GetBytes(str);
            ns?.Write(bytes,0,bytes.Length);
        }
        catch (Exception e)
        {
            Console.WriteLine(e.ToString());
        }
    }
    public string Read()
    {
        Debug.Log("OKK");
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
    static String[] debugInput = { "1,0", "0,1", "-1,0", "0,-1"};
    static int di=0;
    public static string ReadDebug()
    {
        Thread.Sleep(10);
        System.Random r = new System.Random();
        di = r.Next(0, debugInput.Length);
        String ret = debugInput[di];
        Debug.Log(ret);
        return ret;
    }
    string fileName;
    void setFile(string str)
    { // unity用では削除
        fileName = str;
    }
    public void receiver()
    {
        while (true)
        {
            File.AppendAllText(fileName!, Read());
            File.AppendAllText(fileName!, "\n");
        }
    }
}
