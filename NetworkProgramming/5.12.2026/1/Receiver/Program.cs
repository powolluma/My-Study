using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
class UnicastReceiver
{
    static void Main()
    {
        // 1. Привязываем UdpClient к локальному порту, на который будут приходить пакеты.
        // IPAddress.Any означает прослушивание на всех сетевых интерфейсах.
        using var udpClient = new UdpClient(7000);
        Console.WriteLine("Unicast-сервер слушает порт 7000...");
        
        // 2. Бесконечный цикл приёма датаграмм.
        while (true)
        {
            // 3. Receive блокирует поток до получения пакета и возвращает данные вместе с информацией об отправителе (remoteEndPoint).
            IPEndPoint remoteEndPoint = new IPEndPoint(IPAddress.Any, 0);
            
            byte[] receivedBytes = udpClient.Receive(ref remoteEndPoint);
            
            string receivedMessage = Encoding.UTF8.GetString(receivedBytes);
            
            Console.WriteLine($"Получено от {remoteEndPoint}: {receivedMessage}");


            // 4. (Опционально) Отправляем ответ обратно по адресу отправителя.
            // Это тоже unicast, но уже в обратном направлении.
            byte[] response = Encoding.UTF8.GetBytes("Эхо: " + receivedMessage);
            udpClient.Send(response, response.Length, remoteEndPoint);
            Console.WriteLine("Сообщение получено");
        }
    }
}