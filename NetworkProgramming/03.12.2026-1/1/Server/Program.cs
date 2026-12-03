using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;


// Сеть
class CurrencyServer
{
    public int MaxClients = 5;
    public int MaxRequests = 10;
    public Action<string> OnLog;

    // Курсы
    Dictionary<string, double> rates = new Dictionary<string, double>
    {
        { "USD", 1 }, { "EURO", 0.92 }, { "UAH", 41.5 }, { "GBP", 0.79 }
    };

    Dictionary<string, string> users = new Dictionary<string, string>();
    Dictionary<string, DateTime> blocked = new Dictionary<string, DateTime>();
    int clients = 0;
    object lockObj = new object();
    TcpListener listener;

    public void AddUser(string name, string password)
    {
        lock (lockObj) { users[name] = password; }
    }

    public void Start(int port)
    {
        listener = new TcpListener(IPAddress.Any, port);
        listener.Start();
        Thread t = new Thread(AcceptLoop);
        t.IsBackground = true;
        t.Start();
        Log("Сервер запущен, порт " + port);
    }

    public void Stop()
    {
        listener.Stop();
        Log("Сервер остановлен");
    }

    void Log(string text)
    {
        string line = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss ") + text;
        lock (lockObj) { File.AppendAllText("server.log", line + "\r\n", Encoding.UTF8); }
        if (OnLog != null) OnLog(line);
    }

    void AcceptLoop()
    {
        while (true)
        {
            try
            {
                TcpClient tcp = listener.AcceptTcpClient();
                Thread t = new Thread(() => Handle(tcp));
                t.IsBackground = true;
                t.Start();
            }
            catch { break; }
        }
    }

    void Handle(TcpClient tcp)
    {
        string ip = tcp.Client.RemoteEndPoint.ToString();
        string name = "";
        bool counted = false;
        bool loggedIn = false;

        try
        {
            using (tcp)
            {
                StreamReader reader = new StreamReader(tcp.GetStream(), Encoding.UTF8);
                StreamWriter writer = new StreamWriter(tcp.GetStream(), Encoding.UTF8);
                writer.AutoFlush = true;

                // Лимит клиентов
                lock (lockObj)
                {
                    if (clients < MaxClients) { clients++; counted = true; }
                }
                if (!counted)
                {
                    writer.WriteLine("Сервер перегружен");
                    Log(ip + " отказ: сервер перегружен");
                    return;
                }

                // Вход
                string[] p = (reader.ReadLine() ?? "").Split(' ');
                if (p.Length != 3 || p[0] != "LOGIN")
                {
                    writer.WriteLine("Неверный запрос");
                    return;
                }
                name = p[1];

                bool ok;
                lock (lockObj) { ok = users.ContainsKey(name) && users[name] == p[2]; }
                if (!ok)
                {
                    writer.WriteLine("Неверный логин или пароль");
                    Log(ip + " неверный вход: " + name);
                    return;
                }

                // Блок минута
                DateTime until;
                lock (lockObj) { blocked.TryGetValue(name, out until); }
                if (until > DateTime.Now)
                {
                    int sec = (int)(until - DateTime.Now).TotalSeconds + 1;
                    writer.WriteLine("Лимит запросов. Повторите через " + sec + " сек");
                    Log(ip + " " + name + " отказ: блокировка");
                    return;
                }

                writer.WriteLine("OK");
                loggedIn = true;
                Log("Подключился: " + name + " (" + ip + ")");

                // Запросы
                int count = 0;
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (line == "BYE") break;

                    string[] c = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    if (c.Length != 2)
                    {
                        writer.WriteLine("Формат: USD EURO");
                        continue;
                    }
                    string a = c[0].ToUpper();
                    string b = c[1].ToUpper();
                    if (!rates.ContainsKey(a) || !rates.ContainsKey(b))
                    {
                        writer.WriteLine("Неизвестная валюта");
                        continue;
                    }

                    count++;
                    double r = rates[b] / rates[a];
                    string rate = r.ToString("F4", CultureInfo.InvariantCulture);
                    Log(name + " запрос " + a + " " + b + " -> " + rate);

                    // Лимит запросов
                    if (count >= MaxRequests)
                    {
                        writer.WriteLine("LIMIT " + rate);
                        lock (lockObj) { blocked[name] = DateTime.Now.AddMinutes(1); }
                        Log(name + " достиг лимита запросов");
                        break;
                    }
                    writer.WriteLine("OK " + rate);
                }
            }
        }
        catch { }
        finally
        {
            lock (lockObj) { if (counted) clients--; }
            if (loggedIn) Log("Отключился: " + name + " (" + ip + ")");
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

        CurrencyServer server = new CurrencyServer();
        server.OnLog = Console.WriteLine;
        server.Start(9999);

        Console.WriteLine("Команды:");
        Console.WriteLine("adduser <логин> <пароль>");
        Console.WriteLine("maxreq <число> - макс. запросов");
        Console.WriteLine("maxclients <число> - макс. клиентов");
        Console.WriteLine("exit");

        while (true)
        {
            string[] p = Console.ReadLine().Split(' ');
            if (p[0] == "exit") break;

            if (p[0] == "adduser" && p.Length == 3)
            {
                server.AddUser(p[1], p[2]);
                Console.WriteLine("Пользователь добавлен");
            }
            else if (p[0] == "maxreq" && p.Length == 2)
            {
                server.MaxRequests = int.Parse(p[1]);
                Console.WriteLine("Макс. запросов: " + p[1]);
            }
            else if (p[0] == "maxclients" && p.Length == 2)
            {
                server.MaxClients = int.Parse(p[1]);
                Console.WriteLine("Макс. клиентов: " + p[1]);
            }
            else
            {
                Console.WriteLine("Неверная команда");
            }
        }
        server.Stop();
    }
}
