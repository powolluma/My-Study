using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace MulticastSender
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            var multicastAddress = IPAddress.Parse("239.1.1.1");
            int port = 7200;
            var groupEndPoint = new IPEndPoint(multicastAddress, port);

            using var udp = new UdpClient();
            
            // Ограничение до локальной подсети
            udp.Client.SetSocketOption(SocketOptionLevel.IP, SocketOptionName.MulticastTimeToLive, 1);

            Console.WriteLine($"Запуск рассылки на {multicastAddress}:{port}. Нажмите Ctrl+C для выхода.\n");

            int counter = 1;
            while (true)
            {
                string message = $"Привет группе! Сообщение №{counter}";
                byte[] data = Encoding.UTF8.GetBytes(message);

                udp.Send(data, data.Length, groupEndPoint);
                Console.WriteLine($"Отправлено: {message}");

                counter++;
                Thread.Sleep(2000);
            }
        }
    }
}
