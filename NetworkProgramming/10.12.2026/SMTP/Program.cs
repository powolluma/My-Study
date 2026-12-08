using System;
using System.IO;
using System.Net;
using System.Net.Mail;

namespace SMTP_Task
{
    class Program
    {
        static void Main(string[] args)
        {
            // Настройки сервера
            string smtpServer = "smtp.yandex.ru";
            int port = 587;
            string senderEmail = "your_email@yandex.ru"; // ваша почта
            string senderPassword = "your_app_password"; // пароль приложения
            string recipientEmail = "friend@example.com"; // почта получателя

            // Путь к файлу
            string filePath = "report.txt";

            // Создание файла для вложения
            File.WriteAllText(filePath, "Этот файл создан программно в рамках задания по SMTP.");

            // Настройка SmtpClient
            SmtpClient client = new SmtpClient(smtpServer, port);
            client.EnableSsl = true;
            client.Credentials = new NetworkCredential(senderEmail, senderPassword);

            // Формирование письма
            MailMessage message = new MailMessage();
            message.From = new MailAddress(senderEmail, "Студент");
            message.To.Add(new MailAddress(recipientEmail));
            message.Subject = "Практическая работа по SMTP";

            // тело письма
            message.Body = @"
                <h2>Привет!</h2>
                <p>Это письмо отправлено из C# приложения.</p>
                <p>Мои навыки:</p>
                <ul>
                    <li>Работа с SmtpClient</li>
                    <li>HTML-верстка в письме</li>
                    <li>Отправка вложений</li>
                </ul>";
            message.IsBodyHtml = true;

            // Добавление вложения
            Attachment attachment = new Attachment(filePath);
            message.Attachments.Add(attachment);

            // Отправка
            try
            {
                client.Send(message);
                Console.WriteLine("Письмо успешно отправлено!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка при отправке: " + ex.Message);
            }
            finally
            {
                // Очистка ресурсов
                attachment.Dispose();
                message.Dispose();
            }
        }
    }
}
