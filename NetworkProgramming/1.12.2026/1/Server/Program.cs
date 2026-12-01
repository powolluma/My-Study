using System.Net;
using System.Net.Sockets;

// Набор цитат
string[] quotes =
{
    "Знание - сила.",
    "Тише едешь - дальше будешь.",
    "Без труда не вытащишь и рыбку из пруда.",
    "Семь раз отмерь, один раз отрежь.",
    "Век живи - век учись.",
    "Утро вечера мудренее.",
    "Не откладывай на завтра то, что можно сделать сегодня."
};

// Задание 4
var users = new Dictionary<string, string>
{
    { "ivan", "123" },
    { "anna", "456" }
};

int maxQuotes = 3;      // максимум цитат на одного клиента
int maxClients = 2;     // максимум клиентов одновременно
int clientCount = 0;    // подключенные клиенты

object logLock = new object();
string logFile = "log.txt";

var listener = new TcpListener(IPAddress.Any, 8888);
listener.Start();
Console.WriteLine("Сервер запущен, порт 8888");

while (true)
{
    TcpClient client = listener.AcceptTcpClient();
    Task.Run(() => HandleClient(client));
}

void HandleClient(TcpClient client)
{
    int current = Interlocked.Increment(ref clientCount);

    string who = client.Client.RemoteEndPoint!.ToString()!;
    DateTime connectTime = DateTime.Now;
    List<string> sentQuotes = new List<string>();
    bool loggedIn = false;

    try
    {
        using (client)
        using (var stream = client.GetStream())
        using (var reader = new StreamReader(stream))
        using (var writer = new StreamWriter(stream) { AutoFlush = true })
        {
            string? name = reader.ReadLine();
            string? password = reader.ReadLine();

            // Задание 3
            if (current > maxClients)
            {
                writer.WriteLine("Сервер сейчас перегружен. Попробуйте подключиться позже.");
                return;
            }

            // Задание 4
            if (name == null || !users.ContainsKey(name) || users[name] != password)
            {
                writer.WriteLine("Неверное имя или пароль.");
                return;
            }

            writer.WriteLine("OK");
            loggedIn = true;
            who = name + " (" + who + ")";
            Console.WriteLine($"{connectTime}: подключился {who}");

            while (true)
            {
                string? command = reader.ReadLine();

                if (command == null || command == "EXIT")
                    break;

                if (command == "GET")
                {
                    // Задание 2
                    if (sentQuotes.Count >= maxQuotes)
                    {
                        writer.WriteLine("LIMIT: Вы получили максимум цитат. Соединение закрыто.");
                        break;
                    }

                    string quote = quotes[Random.Shared.Next(quotes.Length)];
                    writer.WriteLine(quote);
                    sentQuotes.Add(quote);
                }
            }
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine("Ошибка: " + ex.Message);
    }
    finally
    {
        Interlocked.Decrement(ref clientCount);
    }

    // логи, кто зашел
    if (loggedIn)
    {
        DateTime disconnectTime = DateTime.Now;
        Console.WriteLine($"{disconnectTime}: отключился {who}");

        lock (logLock)
        {
            using (var log = new StreamWriter(logFile, true))
            {
                log.WriteLine($"Клиент: {who}");
                log.WriteLine($"Подключился: {connectTime}");
                log.WriteLine("Цитаты:");
                foreach (string q in sentQuotes)
                    log.WriteLine("  " + q);
                log.WriteLine($"Отключился: {disconnectTime}");
                log.WriteLine("-----");
            }
        }
    }
}
