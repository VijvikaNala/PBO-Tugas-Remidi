using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using SpaceInvaders.Managers;

namespace SpaceInvaders
{
    public partial class Form1 : Form
    {
        private GameManager _gameManager;
        private System.Windows.Forms.Timer _gameTimer;
        private Stopwatch _stopwatch;
        private float _deltaTime;

        public Form1()
        {
            InitializeComponent();

            // Mengatur tampilan form
            Text = "Space Invaders";
            ClientSize = new Size(750, 600);
            BackColor = Color.Black;
            DoubleBuffered = true;
            KeyPreview = true;

            // Membuat objek pengelola permainan
            _gameManager = new GameManager();

            // Membuat stopwatch untuk menghitung waktu
            _stopwatch = new Stopwatch();

            // Mengatur timer permainan
            _gameTimer = new System.Windows.Forms.Timer();
            _gameTimer.Interval = 16;
            _gameTimer.Tick += GameTimer_Tick;

            // Menghubungkan event keyboard dan gambar
            KeyDown += Form1_KeyDown;
            KeyUp += Form1_KeyUp;
            Paint += Form1_Paint;

            _stopwatch.Start();
            _gameTimer.Start();
        }

        // Memperbarui permainan secara berkala
        private void GameTimer_Tick(object? sender, EventArgs e)
        {
            _deltaTime = (float)_stopwatch.Elapsed.TotalSeconds;
            _stopwatch.Restart();

            _gameManager.Update(_deltaTime);

            Invalidate();
        }

        // Menggambar objek permainan
        private void Form1_Paint(object? sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;

            graphics.Clear(Color.Black);

            _gameManager.Draw(graphics);

            // Menampilkan informasi permainan
            using Font font = new Font("Arial", 12, FontStyle.Bold);

            graphics.DrawString(
                $"Score: {_gameManager.Score}",
                font,
                Brushes.White,
                10,
                10
            );

            graphics.DrawString(
                $"HP: {_gameManager.HP}",
                font,
                Brushes.White,
                10,
                35
            );

            graphics.DrawString(
                $"Level: {_gameManager.Level}",
                font,
                Brushes.White,
                10,
                60
            );

            // Menampilkan kondisi game over
            if (_gameManager.GameOver)
            {
                using Font gameOverFont = new Font(
                    "Arial",
                    28,
                    FontStyle.Bold
                );

                string pesan = "GAME OVER";
                SizeF ukuran = graphics.MeasureString(
                    pesan,
                    gameOverFont
                );

                graphics.DrawString(
                    pesan,
                    gameOverFont,
                    Brushes.Red,
                    (ClientSize.Width - ukuran.Width) / 2,
                    250
                );

                graphics.DrawString(
                    "Press R to Restart",
                    font,
                    Brushes.White,
                    290,
                    300
                );
            }
        }

        // Mengatur input ketika tombol ditekan
        private void Form1_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left || e.KeyCode == Keys.A)
                _gameManager.AturGerakan(-1);

            else if (e.KeyCode == Keys.Right || e.KeyCode == Keys.D)
                _gameManager.AturGerakan(1);

            else if (e.KeyCode == Keys.Space)
                _gameManager.Tembak();

            else if (e.KeyCode == Keys.R && _gameManager.GameOver)
                _gameManager.MulaiPermainan();
        }

        // Menghentikan gerakan ketika tombol dilepas
        private void Form1_KeyUp(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left ||
                e.KeyCode == Keys.A ||
                e.KeyCode == Keys.Right ||
                e.KeyCode == Keys.D)
            {
                _gameManager.AturGerakan(0);
            }
        }
    }
}
