using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

class DiceForm : Form
{
    const string ApiKey = "убрал на всякий";

    ComboBox mode = new ComboBox { Left = 20, Top = 15, Width = 260, DropDownStyle = ComboBoxStyle.DropDownList };
    Button roll = new Button { Left = 20, Top = 220, Width = 260, Height = 35, Text = "Бросить" };
    Label info = new Label { Left = 20, Top = 270, Width = 260, Height = 80 };
    int[] dice = { 1, 1 };
    int player = 0, firstSum;
    int[] score = new int[2];
    Random random = new Random();

    DiceForm()
    {
        Text = "Кости";
        ClientSize = new Size(300, 360);
        DoubleBuffered = true;
        mode.Items.AddRange(new object[] { "Человек - человек", "Человек - компьютер" });
        mode.SelectedIndex = 0;
        mode.SelectedIndexChanged += (s, e) => { player = 0; score = new int[2]; info.Text = "Ход: игрок 1"; };
        roll.Click += async (s, e) => await Turn();
        info.Text = "Ход: игрок 1";
        Controls.AddRange(new Control[] { mode, roll, info });
    }

    string Name2 => mode.SelectedIndex == 0 ? "Игрок 2" : "Компьютер";

    async Task Turn()
    {
        roll.Enabled = mode.Enabled = false;
        try
        {
            int sum = await Roll();
            if (player == 0)
            {
                firstSum = sum;
                player = 1;
                info.Text = $"Игрок 1: {sum}\nХод: {Name2}";
                if (mode.SelectedIndex == 1)
                {
                    await Task.Delay(1000);
                    Finish(await Roll());
                }
            }
            else Finish(sum);
        }
        catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        roll.Enabled = mode.Enabled = true;
    }

    void Finish(int secondSum)
    {
        string result = "Ничья";
        if (firstSum > secondSum) { score[0]++; result = "Победил игрок 1"; }
        if (secondSum > firstSum) { score[1]++; result = "Победил " + Name2; }
        info.Text = $"Игрок 1: {firstSum}, {Name2}: {secondSum}\n{result}\nСчет {score[0]}:{score[1]}";
        player = 0;
    }

    // Значения из API
    async Task<int[]> GetNumbers()
    {
        using (var web = new WebClient())
        {
            web.Encoding = Encoding.UTF8;
            web.Headers[HttpRequestHeader.ContentType] = "application/json";
            string body = "{\"jsonrpc\":\"2.0\",\"method\":\"generateIntegers\",\"params\":{\"apiKey\":\"" +
                          ApiKey + "\",\"n\":2,\"min\":1,\"max\":6},\"id\":1}";
            string json = await web.UploadStringTaskAsync("https://api.random.org/json-rpc/4/invoke", body);
            Match m = Regex.Match(json, @"""data"":\s*\[(\d),\s*(\d)\]");
            if (!m.Success) throw new Exception(json);
            return new[] { int.Parse(m.Groups[1].Value), int.Parse(m.Groups[2].Value) };
        }
    }

    async Task<int> Roll()
    {
        int[] result = await GetNumbers();
        for (int i = 0; i < 15; i++)    // анимация броска
        {
            dice = new[] { random.Next(1, 7), random.Next(1, 7) };
            Invalidate();
            await Task.Delay(40 + i * 8);
        }
        dice = result;
        Invalidate();
        return result[0] + result[1];
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        for (int d = 0; d < 2; d++)
        {
            int x = 30 + d * 140, y = 80, n = dice[d];
            g.FillRectangle(Brushes.White, x, y, 100, 100);
            g.DrawRectangle(Pens.Black, x, y, 100, 100);
            Action<int, int> dot = (col, row) => g.FillEllipse(Brushes.Black, x + 12 + col * 30, y + 12 + row * 30, 16, 16);
            if (n % 2 == 1) dot(1, 1);
            if (n > 1) { dot(0, 0); dot(2, 2); }
            if (n > 3) { dot(2, 0); dot(0, 2); }
            if (n == 6) { dot(0, 1); dot(2, 1); }
        }
    }

    [STAThread]
    static void Main()
    {
        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
        Application.Run(new DiceForm());
    }
}
