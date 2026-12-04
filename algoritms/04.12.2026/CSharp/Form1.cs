using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace MemoryGame
{
    public partial class Form1 : Form
    {
        const int Size = 4;
        const int TotalPairs = 8;
        const int MaxMoves = 20;
        const int MaxHistory = 5;
        const string HistoryFile = "memory_history.txt";

        TableLayoutPanel gridPanel = new TableLayoutPanel();
        Label lblMoves = new Label();
        Label lblPairs = new Label();
        Label lblStatus = new Label();
        Button btnNewGame = new Button();
        ListBox lstHistory = new ListBox();
        Timer timerHide = new Timer();

        Button[,] cards = new Button[Size, Size];
        int[,] values = new int[Size, Size];
        bool[,] found = new bool[Size, Size];

        Button first = null;
        Button second = null;
        int moves, pairs;
        bool waiting, finished;
        Random rnd = new Random();
        List<string> history = new List<string>();

        public Form1()
        {
            InitializeComponent();
            CreateInterface();
            CreateCards();
            LoadHistory();
            NewGame();
        }

        // элементы интерфейса
        void CreateInterface()
        {
            Text = "Найди пару";
            ClientSize = new Size(560, 440);

            lblMoves.Text = "Ходов: 0";
            lblMoves.Location = new Point(10, 10);
            lblPairs.Text = "Пары: 0 из 8";
            lblPairs.Location = new Point(150, 10);

            gridPanel.Location = new Point(10, 40);
            gridPanel.Size = new Size(320, 320);
            gridPanel.RowCount = Size;
            gridPanel.ColumnCount = Size;
            for (int i = 0; i < Size; i++)
            {
                gridPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 25));
                gridPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            }

            lblStatus.Location = new Point(10, 370);
            lblStatus.AutoSize = true;

            btnNewGame.Text = "Новая игра";
            btnNewGame.Location = new Point(10, 395);
            btnNewGame.Size = new Size(320, 30);
            btnNewGame.Click += btnNewGame_Click;

            lstHistory.Location = new Point(350, 40);
            lstHistory.Size = new Size(190, 200);

            timerHide.Interval = 800;
            timerHide.Tick += timerHide_Tick;

            Controls.AddRange(new Control[] { lblMoves, lblPairs, gridPanel,
                lblStatus, btnNewGame, lstHistory });

            FormClosing += Form1_FormClosing;
        }

        // Задание 1
        void CreateCards()
        {
            for (int r = 0; r < Size; r++)
            {
                for (int c = 0; c < Size; c++)
                {
                    Button btn = new Button();
                    btn.Dock = DockStyle.Fill;
                    btn.Font = new Font("Arial", 18);
                    btn.Tag = new Point(r, c);
                    btn.Click += Card_Click;
                    gridPanel.Controls.Add(btn, c, r);
                    cards[r, c] = btn;
                }
            }
        }

        // Задание 2
        void NewGame()
        {
            timerHide.Stop();

            List<int> numbers = new List<int>();
            for (int i = 1; i <= TotalPairs; i++)
            {
                numbers.Add(i);
                numbers.Add(i);
            }
            numbers = numbers.OrderBy(x => rnd.Next()).ToList();

            int k = 0;
            for (int r = 0; r < Size; r++)
            {
                for (int c = 0; c < Size; c++)
                {
                    values[r, c] = numbers[k];
                    k++;
                    found[r, c] = false;
                    cards[r, c].Text = "";
                    cards[r, c].Enabled = true;
                }
            }

            first = null;
            second = null;
            moves = 0;
            pairs = 0;
            waiting = false;
            finished = false;

            UpdateLabels();
            lblStatus.Text = "Игра началась";
        }

        void UpdateLabels()
        {
            lblMoves.Text = "Ходов: " + moves;
            lblPairs.Text = "Пары: " + pairs + " из " + TotalPairs;
        }

        void btnNewGame_Click(object sender, EventArgs e)
        {
            NewGame();
        }

        // Задание 3
        void Card_Click(object sender, EventArgs e)
        {
            if (finished || waiting) return;

            Button btn = (Button)sender;
            Point p = (Point)btn.Tag;

            if (found[p.X, p.Y]) return;
            if (btn == first) return;

            btn.Text = values[p.X, p.Y].ToString();

            if (first == null)
            {
                first = btn;
                return;
            }

            second = btn;
            moves++;

            Point p1 = (Point)first.Tag;
            Point p2 = (Point)second.Tag;

            if (values[p1.X, p1.Y] == values[p2.X, p2.Y])
            {
                found[p1.X, p1.Y] = true;
                found[p2.X, p2.Y] = true;
                pairs++;
                first = null;
                second = null;
                lblStatus.Text = "Найдена пара!";
            }
            else
            {
                waiting = true;
                lblStatus.Text = "Не совпало";
                timerHide.Start();   // Задание 4
            }

            UpdateLabels();
            CheckResult();
        }

        // Задание 4
        void timerHide_Tick(object sender, EventArgs e)
        {
            timerHide.Stop();
            first.Text = "";
            second.Text = "";
            first = null;
            second = null;
            waiting = false;
        }

        // Задание 5
        void CheckResult()
        {
            if (pairs == TotalPairs)
                FinishGame("Победа!", "Победа");
            else if (moves >= MaxMoves)
                FinishGame("Проигрыш: ходы закончились", "Проигрыш");
        }

        void FinishGame(string status, string result)
        {
            finished = true;
            lblStatus.Text = status;
            AddHistory(result + ", ходов: " + moves);
        }

        // Задание 6
        void AddHistory(string line)
        {
            history.Add(line);
            while (history.Count > MaxHistory)
                history.RemoveAt(0);

            lstHistory.Items.Clear();
            foreach (string s in history)
                lstHistory.Items.Add(s);

            File.WriteAllLines(HistoryFile, history);
        }

        void LoadHistory()
        {
            if (File.Exists(HistoryFile))
            {
                string[] lines = File.ReadAllLines(HistoryFile);
                history = lines.Where(x => x.Trim() != "").ToList();
                while (history.Count > MaxHistory)
                    history.RemoveAt(0);
                foreach (string s in history)
                    lstHistory.Items.Add(s);
            }
        }

        // Задание 7
        void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!finished && moves > 0)
            {
                DialogResult res = MessageBox.Show("Игра не завершена. Выйти?",
                    "Выход", MessageBoxButtons.YesNo);
                if (res == DialogResult.No)
                    e.Cancel = true;
            }
        }
    }
}
