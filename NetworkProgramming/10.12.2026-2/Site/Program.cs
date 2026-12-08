using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;

// Данные одного запуска поиска
class Search
{
    public string Text, Host;
    public Queue<Uri> Pages = new Queue<Uri>();
    public HashSet<string> Seen = new HashSet<string>();
    public ConcurrentQueue<string> Messages = new ConcurrentQueue<string>();
    public ManualResetEventSlim Resume = new ManualResetEventSlim(true);
    public Thread[] Workers = new Thread[16];
    public volatile int ThreadCount;
    public volatile bool Stopped;
    public int Busy;
    public object Sync = new object();

    static string Clean(string host) => host.StartsWith("www.") ? host.Substring(4) : host;

    public void Work(int number)
    {
        // лишние потоки завершаются
        while (!Stopped && number < ThreadCount)
        {
            Resume.Wait();
            Uri page = null;
            lock (Sync)
                if (!Stopped && Pages.Count > 0) { page = Pages.Dequeue(); Busy++; }
            if (page == null) { Thread.Sleep(100); continue; }

            try { Parse(page); }
            catch (Exception ex) { Messages.Enqueue($"Ошибка: {page} - {ex.Message}"); }
            finally { lock (Sync) Busy--; }
        }
    }

    void Parse(Uri page)
    {
        var request = (HttpWebRequest)WebRequest.Create(page);
        request.Timeout = 10000;
        request.UserAgent = "StudentSearch";
        string html;
        using (var response = (HttpWebResponse)request.GetResponse())
        {
            if (!response.ContentType.Contains("text/html")) return;
            Encoding encoding = Encoding.UTF8;
            try { if (!string.IsNullOrEmpty(response.CharacterSet)) encoding = Encoding.GetEncoding(response.CharacterSet.Trim('"')); }
            catch (ArgumentException) { }
            using (var reader = new StreamReader(response.GetResponseStream(), encoding))
                html = reader.ReadToEnd();
        }

        string plain = Regex.Replace(html, @"<(script|style)[^>]*>.*?</\1>|<[^>]+>", " ", RegexOptions.Singleline | RegexOptions.IgnoreCase);
        plain = Regex.Replace(WebUtility.HtmlDecode(plain), @"\s+", " ");
        int at = plain.IndexOf(Text, StringComparison.OrdinalIgnoreCase);

        lock (Sync)
        {
            if (Stopped) return;
            if (at >= 0)
            {
                int start = Math.Max(0, at - 60);
                string fragment = plain.Substring(start, Math.Min(plain.Length - start, Text.Length + 120));
                File.AppendAllText("journal.txt",
                    $"=== {DateTime.Now} ===\r\nАдрес: {page}\r\nФрагмент: {fragment}\r\nСтраница:\r\n{html}\r\n\r\n");
                Messages.Enqueue("Найдено: " + page);
            }
            foreach (Match m in Regex.Matches(html, @"<a\s[^>]*?href\s*=\s*[""']([^""'#]+)", RegexOptions.IgnoreCase))
            {
                Uri link;
                if (Uri.TryCreate(page, WebUtility.HtmlDecode(m.Groups[1].Value), out link)
                    && link.Scheme.StartsWith("http") && Clean(link.Host) == Clean(Host)
                    && Seen.Add(link.GetLeftPart(UriPartial.Query)))
                    Pages.Enqueue(link);
            }
        }
    }
}

class SearchForm : Form
{
    TextBox url = new TextBox { Left = 110, Top = 10, Width = 370, Text = "https://example.com" };
    TextBox text = new TextBox { Left = 110, Top = 40, Width = 370 };
    NumericUpDown seconds = new NumericUpDown { Left = 110, Top = 70, Minimum = 1, Maximum = 3600, Value = 60 };
    NumericUpDown threads = new NumericUpDown { Left = 360, Top = 70, Minimum = 1, Maximum = 16, Value = 4 };
    Button start = new Button { Left = 10, Top = 105, Width = 150, Text = "Запустить" };
    Button pause = new Button { Left = 170, Top = 105, Width = 150, Text = "Пауза", Enabled = false };
    Button stop = new Button { Left = 330, Top = 105, Width = 150, Text = "Стоп", Enabled = false };
    ListBox log = new ListBox { Left = 10, Top = 140, Width = 470, Height = 250, HorizontalScrollbar = true };
    System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer { Interval = 200 };
    Stopwatch watch = new Stopwatch();
    Search search;

    SearchForm()
    {
        Text = "Поиск по сайту";
        ClientSize = new Size(490, 400);
        Controls.AddRange(new Control[] { url, text, seconds, threads, start, pause, stop, log });
        AddLabel("Сайт", 10, 13); AddLabel("Что искать", 10, 43);
        AddLabel("Макс. секунд", 10, 73); AddLabel("Потоков", 270, 73);
        start.Click += (s, e) => Start();
        stop.Click += (s, e) => Finish("Остановлено");
        pause.Click += (s, e) =>
        {
            if (search.Resume.IsSet) { search.Resume.Reset(); watch.Stop(); pause.Text = "Продолжить"; }
            else { search.Resume.Set(); watch.Start(); pause.Text = "Пауза"; }
        };
        timer.Tick += (s, e) => Tick();
    }

    void AddLabel(string name, int x, int y) => Controls.Add(new Label { Text = name, Left = x, Top = y, AutoSize = true });

    void Start()
    {
        Uri site;
        if (!Uri.TryCreate(url.Text, UriKind.Absolute, out site) || !site.Scheme.StartsWith("http") || text.Text.Trim() == "")
        {
            MessageBox.Show("Укажите адрес (http/https) и текст");
            return;
        }
        search = new Search { Text = text.Text.Trim(), Host = site.Host };
        search.Pages.Enqueue(site);
        search.Seen.Add(site.GetLeftPart(UriPartial.Query));
        log.Items.Clear();
        watch.Restart();
        timer.Start();
        start.Enabled = false;
        pause.Enabled = stop.Enabled = true;
    }

    void ShowMessages()
    {
        string message;
        while (search.Messages.TryDequeue(out message)) log.Items.Add(message);
    }

    void Tick()
    {
        ShowMessages();
        if (watch.Elapsed.TotalSeconds >= (double)seconds.Value) { Finish("Время вышло"); return; }
        bool done;
        lock (search.Sync) done = search.Pages.Count == 0 && search.Busy == 0;
        if (done) { Finish("Поиск завершен"); return; }

        search.ThreadCount = (int)threads.Value;
        for (int i = 0; i < search.ThreadCount; i++)
        {
            if (search.Workers[i] != null && search.Workers[i].IsAlive) continue;
            Search current = search;
            int number = i;
            current.Workers[i] = new Thread(() => current.Work(number)) { IsBackground = true };
            current.Workers[i].Start();
        }
    }

    void Finish(string reason)
    {
        timer.Stop();
        lock (search.Sync) search.Stopped = true;
        search.Resume.Set();
        ShowMessages();
        log.Items.Add($"{reason}. Результаты в journal.txt (если были совпадения)");
        start.Enabled = true;
        pause.Enabled = stop.Enabled = false;
        pause.Text = "Пауза";
    }

    [STAThread]
    static void Main()
    {
        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
        ServicePointManager.DefaultConnectionLimit = 16;
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        Application.Run(new SearchForm());
    }
}
