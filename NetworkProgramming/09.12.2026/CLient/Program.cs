using System;
using System.IO;
using System.Net.Sockets;
using System.Text;

class Program
{
    static void Main()
    {
        string host = "example.com";
        int port = 80; // порт

        try
        {
            // HTTP работает поверх TCP
            using var client = new TcpClient(host, port);
            using var stream = client.GetStream();

            // HTTP запрос
            string request =
                "GET / HTTP/1.1\r\n" +          // метод, путь, версия
                "Host: example.com\r\n" +       // обязательный заголовок
                "Connection: close\r\n" +       // закрыть соединение после ответа
                "\r\n";                         // конец заголовков

            byte[] requestBytes = Encoding.ASCII.GetBytes(request);
            stream.Write(requestBytes, 0, requestBytes.Length);

            // Чтение ответа полностью
            var memory = new MemoryStream();
            stream.CopyTo(memory);
            string response = Encoding.UTF8.GetString(memory.ToArray());

            // Отделение пустой строки
            int border = response.IndexOf("\r\n\r\n", StringComparison.Ordinal);
            if (border < 0)
            {
                Console.WriteLine("Некорректный ответ");
                return;
            }

            string head = response.Substring(0, border);
            string body = response.Substring(border + 4);

            // первая строка статус
            string[] lines = head.Split("\r\n");

            Console.WriteLine("Статус-строка");
            Console.WriteLine(lines[0]);

            Console.WriteLine("\nЗаголовки");
            for (int i = 1; i < lines.Length; i++)
            {
                Console.WriteLine(lines[i]);
            }

            Console.WriteLine("\nТело");
            Console.WriteLine(body);
        }
        catch (SocketException e)
        {
            Console.WriteLine("Ошибка подключения: " + e.Message);
        }
        catch (IOException e)
        {
            Console.WriteLine("Ошибка передачи данных: " + e.Message);
        }
    }
}
