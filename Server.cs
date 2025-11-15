using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;

class Server
{
    static void Main()
    {
        var prices = new Dictionary<string, string>()
        {
            { "cpu", "250$" },
            { "gpu", "600$" },
            { "ram", "80$" },
            { "ssd", "120$" },
            { "hdd", "60$" }
        };

        TcpListener listener = new TcpListener(IPAddress.Any, 5000);
        listener.Start();
        Console.WriteLine("server is running...");

        while (true)
        {
            TcpClient client = listener.AcceptTcpClient();
            Console.WriteLine("client is connected");

            NetworkStream stream = client.GetStream();

            byte[] buffer = new byte[1024];
            int bytes;

            while ((bytes = stream.Read(buffer, 0, buffer.Length)) != 0)
            {
                string request = Encoding.UTF8.GetString(buffer, 0, bytes).ToLower();
                Console.WriteLine($"request: {request}");

                string response;

                if (prices.ContainsKey(request))
                    response = $"price {request}: {prices[request]}";
                else
                    response = "spare part not found";

                byte[] respBytes = Encoding.UTF8.GetBytes(response);
                stream.Write(respBytes, 0, respBytes.Length);
            }

            Console.WriteLine("client is disconnected.");
            client.Close();
        }
    }
}
