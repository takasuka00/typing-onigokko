using System;
using System.IO;
using System.Net.Sockets;
using System.Text;

public class TeleCommunicator
    {
        public const int portNum = 1333;
        public const string hostName = "localhost";
        public static string name="自分", opponent="相手";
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
                ns?.Write(bytes);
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
