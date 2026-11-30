using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
class UnicastSender
{
    static void Main()
    {
        // UdpClient
        using var udpClient = new UdpClient();

        // Определение адреса получателя
        var remoteEndPoint = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 7000);
        
        // Данные для отправки
        string message = "Привет!";
        byte[] sendBytes = Encoding.UTF8.GetBytes(message);
        
        // Отправление датаграммы
        udpClient.Send(sendBytes, sendBytes.Length, remoteEndPoint);
        Console.WriteLine($"Датаграмма отправлена");
    }
}
