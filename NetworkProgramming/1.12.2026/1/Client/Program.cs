using System.Net.Sockets;
var client = new QuoteClient();

try
{
    client.Connect("127.0.0.1", 8888);
    Console.WriteLine("Подключено к серверу.");

    while (true)
    {
        Console.WriteLine("Нажмите Enter, чтобы получить цитату, или введите exit для выхода");
        string? input = Console.ReadLine();

        if (input == "exit")
            break;

        Console.WriteLine(client.GetQuote());
    }

    client.Disconnect();
    Console.WriteLine("Отключено.");
}
catch (Exception ex)
{
    Console.WriteLine("Ошибка: " + ex.Message);
}

public class QuoteClient
{
    private TcpClient? client;
    private StreamReader? reader;
    private StreamWriter? writer;

    public void Connect(string host, int port)
    {
        client = new TcpClient(host, port);
        var stream = client.GetStream();
        reader = new StreamReader(stream);
        writer = new StreamWriter(stream) { AutoFlush = true };
    }

    public string GetQuote()
    {
        writer!.WriteLine("GET");
        return reader!.ReadLine() ?? "";
    }

    public void Disconnect()
    {
        if (client == null) return;
        writer!.WriteLine("EXIT");
        client.Close();
        client = null;
    }
}
