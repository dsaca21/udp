using System;
using System.Net.Sockets;
using System.Text;

class Client
{
    static void Main()
    {
        TcpClient client = new TcpClient();
        client.Connect("127.0.0.1", 5000);
        Console.WriteLine("connected to the server.");

        NetworkStream stream = client.GetStream();

        while (true)
        {
            Console.Write("write the name of the component (cpu/gpu/ram/ssd/hdd) or 'exit': ");
            string msg = Console.ReadLine();

            if (msg.ToLower() == "exit")
                break;

            byte[] data = Encoding.UTF8.GetBytes(msg);
            stream.Write(data, 0, data.Length);

            byte[] buffer = new byte[1024];
            int bytes = stream.Read(buffer, 0, buffer.Length);

            string response = Encoding.UTF8.GetString(buffer, 0, bytes);
            Console.WriteLine($"server response: {response}");
        }

        client.Close();
    }
}
