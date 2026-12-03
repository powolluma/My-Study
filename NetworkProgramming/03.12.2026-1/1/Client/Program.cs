using System;
using System.IO;
using System.Net.Sockets;
using System.Text;


// Сеть
class CurrencyClient
{
    TcpClient tcp;
    StreamReader reader;
    StreamWriter writer;
    public bool Connected = false;

    // Подключение
    public string Connect(string host, int port, string login, string password)
    {
        try
        {
            tcp = new TcpClient(host, port);
            reader = new StreamReader(tcp.GetStream(), Encoding.UTF8);
            writer = new StreamWriter(tcp.GetStream(), Encoding.UTF8);
            writer.AutoFlush = true;

            writer.WriteLine("LOGIN " + login + " " + password);
            string answer = reader.ReadLine();
            if (answer == "OK")
            {
                Connected = true;
                return "OK";
            }
            tcp.Close();
            if (answer == null) return "Сервер закрыл соединение";
            return answer.Substring(answer.IndexOf(' ') + 1);
        }
        catch (Exception e)
        {
            return "Ошибка: " + e.Message;
        }
    }

    // Курс
    public string GetRate(string from, string to)
    {
        try
        {
            writer.WriteLine(from + " " + to);
            string answer = reader.ReadLine();
            if (answer == null)
            {
                Connected = false;
                return "Соединение разорвано";
            }

            string[] p = answer.Split(new[] { ' ' }, 2);
            string text = "1 " + from.ToUpper() + " = " + p[1] + " " + to.ToUpper();
            if (p[0] == "OK") return text;
            if (p[0] == "LIMIT")
            {
                Disconnect();
                return text + "\nДостигнут лимит запросов, соединение закрыто. Повторите через минуту";
            }
            return p[1]; // ошибка
        }
        catch (Exception e)
        {
            Connected = false;
            return "Ошибка: " + e.Message;
        }
    }

    public void Disconnect()
    {
        if (Connected)
        {
            try { writer.WriteLine("BYE"); } catch { }
            tcp.Close();
            Connected = false;
        }
    }
}


// Интерфейс
class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        Console.Write("IP сервера (Enter = 127.0.0.1): ");
        string host = Console.ReadLine();
        if (host == "") host = "127.0.0.1";
        Console.Write("Порт (Enter = 9999): ");
        string portText = Console.ReadLine();
        int port = portText == "" ? 9999 : int.Parse(portText);
        Console.Write("Логин: ");
        string login = Console.ReadLine();
        Console.Write("Пароль: ");
        string password = Console.ReadLine();

        CurrencyClient client = new CurrencyClient();
        string result = client.Connect(host, port, login, password);
        if (result != "OK")
        {
            Console.WriteLine(result);
            return;
        }
        Console.WriteLine("Подключено. Введите например: USD EURO. exit - выход");

        while (client.Connected)
        {
            Console.Write("> ");
            string line = Console.ReadLine();
            if (line == "exit") break;

            string[] p = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (p.Length != 2)
            {
                Console.WriteLine("Формат: USD EURO");
                continue;
            }
            Console.WriteLine(client.GetRate(p[0], p[1]));
        }
        client.Disconnect();
    }
}
