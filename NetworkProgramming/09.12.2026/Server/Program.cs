using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        // порт 8080
        var listener = new TcpListener(IPAddress.Loopback, 8080);
        listener.Start();
        Console.WriteLine("HTTP server: http://localhost:8080");

        using var client = await listener.AcceptTcpClientAsync();
        using var stream = client.GetStream();

        var requestBuilder = new StringBuilder();
        var buffer = new byte[4096];

        // чтение запроса до конца заголовка
        while (!requestBuilder.ToString().Contains("\r\n\r\n"))
        {
            int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
            if (bytesRead == 0) break;
            requestBuilder.Append(Encoding.ASCII.GetString(buffer, 0, bytesRead));
        }

        string request = requestBuilder.ToString();

        // разбор первой строки
        string[] parts = request.Split("\r\n")[0].Split(' ');
        string method = parts.Length > 0 ? parts[0] : "";
        string path = parts.Length > 1 ? parts[1] : "";

        string status;
        string body;

        if (method == "GET" && path == "/hello")
        {
            status = "HTTP/1.1 200 OK\r\n";
            body = "Hello, HTTP!";
        }
        else
        {
            status = "HTTP/1.1 404 Not Found\r\n";
            body = "Not Found";
        }

        // ответ
        string response =
            status +
            "Content-Type: text/plain; charset=utf-8\r\n" +
            $"Content-Length: {Encoding.UTF8.GetByteCount(body)}\r\n" +  // длина тела в байтах
            "Connection: close\r\n" +
            "\r\n" + // конец заголовков
            body; // тело

        byte[] responseBytes = Encoding.UTF8.GetBytes(response);
        await stream.WriteAsync(responseBytes, 0, responseBytes.Length);

        listener.Stop();
    }
}
