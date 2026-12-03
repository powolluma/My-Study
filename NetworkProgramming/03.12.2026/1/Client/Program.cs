using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

class ClientInfo
{
    public IPEndPoint EP;
    public DateTime Start;
    public DateTime Last;
    public int Count;
}

class Program
{
    // Настройки
    const int Port = 9999;
    const int MaxClients = 5;
    const int Limit = 10;       // запросы
    const int PeriodSec = 3600; // за час
    const int TimeoutSec = 600; // 10 минут

    // Цены
    static Dictionary<string, int> prices = new Dictionary<string, int>
    {
        { "процессор", 15000 },
        { "видеокарта", 45000 },
        { "оперативная память", 4000 },
        { "материнская плата", 9000 },
        { "блок питания", 5000 },
        { "ssd", 6000 },
        { "hdd", 3500 },
        { "корпус", 4500 },
    };

    static Dictionary<string, ClientInfo> clients = new Dictionary<string, ClientInfo>();
    static Dictionary<string, List<DateTime>> history = new Dictionary<string, List<DateTime>>();
    static object lockObj = new object();
    static UdpClient udp;
    static bool running = true;

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        udp = new UdpClient(Port);
        udp.Client.ReceiveTimeout = 1000;
        Thread thread = new Thread(Run);
        thread.Start();
        Log("Сервер запущен, порт " + Port);
        Console.WriteLine("Команды: list - клиенты, exit - выход");

        // Команды
        while (true)
        {
            string cmd = Console.ReadLine();
            if (cmd == "exit") break;
            if (cmd == "list")
            {
                lock (lockObj)
                {
                    Console.WriteLine("Клиентов: " + clients.Count);
                    foreach (var pair in clients)
                    {
                        int sec = (int)(DateTime.Now - pair.Value.Start).TotalSeconds;
                        Console.WriteLine(pair.Key + "  онлайн " + sec + " сек, запросов " + pair.Value.Count);
                    }
                }
            }
        }

        running = false;
        thread.Join();
        udp.Close();
        Log("Сервер остановлен");
    }

    static void Log(string text)
    {
        string line = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss ") + text;
        Console.WriteLine(line);
        File.AppendAllText("server.log", line + "\r\n", Encoding.UTF8);
    }

    static void Send(string text, IPEndPoint ep)
    {
        try
        {
            byte[] data = Encoding.UTF8.GetBytes(text);
            udp.Send(data, data.Length, ep);
        }
        catch { }
    }

    static void Run()
    {
        while (running)
        {
            try
            {
                IPEndPoint ep = new IPEndPoint(IPAddress.Any, 0);
                byte[] data = udp.Receive(ref ep);
                Handle(Encoding.UTF8.GetString(data).Trim(), ep);
            }
            catch (SocketException) { }
            CheckInactive();
        }
    }

    static void CheckInactive()
    {
        lock (lockObj)
        {
            List<string> remove = new List<string>();
            foreach (var pair in clients)
            {
                if ((DateTime.Now - pair.Value.Last).TotalSeconds > TimeoutSec)
                    remove.Add(pair.Key);
            }
            foreach (string key in remove)
            {
                Send("Неактивность", clients[key].EP);
                clients.Remove(key);
                Log(key + " отключен");
            }
        }
    }

    static void Handle(string text, IPEndPoint ep)
    {
        string key = ep.ToString();
        string[] parts = text.Split(new[] { ' ' }, 2);
        string cmd = parts[0].ToUpper();
        DateTime now = DateTime.Now;

        lock (lockObj)
        {
            // Подключение
            if (cmd == "CONNECT")
            {
                if (clients.ContainsKey(key))
                {
                    Send("OK", ep);
                }
                else if (clients.Count >= MaxClients)
                {
                    Send("Сервер заполнен", ep);
                    Log(key + " отказ");
                }
                else
                {
                    clients[key] = new ClientInfo { EP = ep, Start = now, Last = now };
                    Send("OK", ep);
                    Log(key + " подключился");
                }
                return;
            }

            // Не подключен
            if (!clients.ContainsKey(key))
            {
                Send("Сначала подключитесь", ep);
                return;
            }

            ClientInfo c = clients[key];
            c.Last = now;

            // Отключение
            if (cmd == "BYE")
            {
                int sec = (int)(now - c.Start).TotalSeconds;
                clients.Remove(key);
                Send("OK", ep);
                Log(key + " отключился, время: " + sec + " сек, запросов: " + c.Count);
            }
            // Запрос цены
            else if (cmd == "PRICE" && parts.Length > 1)
            {
                string ip = ep.Address.ToString();
                if (!history.ContainsKey(ip)) history[ip] = new List<DateTime>();
                List<DateTime> h = history[ip];
                h.RemoveAll(t => (now - t).TotalSeconds >= PeriodSec);

                if (h.Count >= Limit)
                {
                    Send("Лимит запросов", ep);
                    Log(key + " превысил лимит");
                    return;
                }
                h.Add(now);
                c.Count++;

                string name = parts[1].Trim().ToLower();
                if (prices.ContainsKey(name))
                {
                    Send(name + ": " + prices[name] + " руб.", ep);
                    Log(key + " запрос '" + name + "' -> " + prices[name]);
                }
                else
                {
                    Send("Товар не найден", ep);
                    Log(key + " запрос '" + name + "' -> не найден");
                }
            }
            else
            {
                Send("Неверная команда", ep);
            }
        }
    }
}
