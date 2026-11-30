using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace MulticastSubscriber
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            var multicastAddress = IPAddress.Parse("239.1.1.1");
            int port = 7200;

            using var udp = new UdpClient();
            
            // Прослушивание одного порта
            udp.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
            udp.Client.Bind(new IPEndPoint(IPAddress.Any, port));

            // Вступение в группу
            udp.JoinMulticastGroup(multicastAddress);
            Console.WriteLine($"Вступили в группу {multicastAddress}:{port}. Ожидание сообщений");

            try
            {
                while (true)
                {
                    IPEndPoint remoteEndPoint = new IPEndPoint(IPAddress.Any, 0);
                    byte[] data = udp.Receive(ref remoteEndPoint);
                    string message = Encoding.UTF8.GetString(data);
                    Console.WriteLine($"[Multicast] {message}");
                }
            }
            catch (SocketException)
            {
                
            }
            finally
            {
                try
                {
                    udp.DropMulticastGroup(multicastAddress);
                    Console.WriteLine("\nПокинули группу");
                }
                catch
                {
                    
                }
            }
        }
    }
}
