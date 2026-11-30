using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

class BroadcastReceiver
{
    static void Main()
    {
        using var udpServer = new UdpClient(7100);
        Console.WriteLine("Ожидание broadcast-сообщений на порту 7100...");

        while (true)
        {
            IPEndPoint remoteEndPoint = new IPEndPoint(IPAddress.Any, 0);
            byte[] receivedBytes = udpServer.Receive(ref remoteEndPoint);
            string message = Encoding.UTF8.GetString(receivedBytes);   
            
            if (message == "ГДЕ_СЕРВЕР?")
            {
                Console.WriteLine("Получен запрос от " + remoteEndPoint);    
                byte[] responseBytes = Encoding.UTF8.GetBytes("Я_СЕРВЕР");
                udpServer.Send(responseBytes, responseBytes.Length, remoteEndPoint);
            }
        }
    }
}
