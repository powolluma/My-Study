using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

class BroadcastSender
{
    static void Main()
    {
        using var udpClient = new UdpClient();
        udpClient.EnableBroadcast = true;
        
        // Ожидание 3 секунды
        udpClient.Client.ReceiveTimeout = 3000;

        var broadcastEndPoint = new IPEndPoint(IPAddress.Broadcast, 7100);
        
        // Сообщение
        byte[] sendBytes = Encoding.UTF8.GetBytes("ГДЕ_СЕРВЕР?");
        udpClient.Send(sendBytes, sendBytes.Length, broadcastEndPoint);
        Console.WriteLine($"Сообщение отправлено на {broadcastEndPoint}");

        try
        {
            // Ожидание входящего пакета
            IPEndPoint serverEndPoint = new IPEndPoint(IPAddress.Any, 0);
            byte[] receivedBytes = udpClient.Receive(ref serverEndPoint);
            string response = Encoding.UTF8.GetString(receivedBytes);

            if (response == "Я_СЕРВЕР")
            {
                Console.WriteLine($"Найден сервер по адресу {serverEndPoint.Address}!");
            }
        }
        catch (SocketException)
        {
            Console.WriteLine("Сервер не найден");
        }
    }
}
