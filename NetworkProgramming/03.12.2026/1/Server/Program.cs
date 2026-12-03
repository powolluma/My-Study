using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

class Program
{
    static UdpClient udp;

    static string Request(string msg)
    {
        // Отправка, ответ
        try
        {
            byte[] data = Encoding.UTF8.GetBytes(msg);
            udp.Send(data, data.Length);
            IPEndPoint ep = null;
            byte[] answer = udp.Receive(ref ep);
            return Encoding.UTF8.GetString(answer);
        }
        catch (SocketException)
        {
            return "ERROR Нет ответа";
        }
    }

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        // Адрес
        Console.Write("IP сервера (Enter = 127.0.0.1): ");
        string host = Console.ReadLine();
        if (host == "") host = "127.0.0.1";
        Console.Write("Порт (Enter = 9999): ");
        string portText = Console.ReadLine();
        int port = portText == "" ? 9999 : int.Parse(portText);

        udp = new UdpClient();
        udp.Client.ReceiveTimeout = 3000;
        udp.Connect(host, port);

        // Подключение
        string answer = Request("CONNECT");
        if (answer != "OK")
        {
            Console.WriteLine(answer);
            return;
        }
        Console.WriteLine("Подключено. Введите товар (list - список, exit - выход)");

        // Запросы
        while (true)
        {
            Console.Write("> ");
            string item = Console.ReadLine();

            if (item == "exit")
            {
                Request("BYE");
                Console.WriteLine("Отключено");
                break;
            }
            if (item == "list")
            {
                Console.WriteLine("процессор, видеокарта, оперативная память, материнская плата, блок питания, ssd, hdd, корпус");
                continue;
            }

            answer = Request("PRICE " + item);
            Console.WriteLine(answer);

            // Сервер отключил
            if (answer.StartsWith("DISCONNECTED") || answer.Contains("Сначала подключитесь"))
                break;
        }
        udp.Close();
    }
}
