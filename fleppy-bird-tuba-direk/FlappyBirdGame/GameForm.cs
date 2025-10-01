using System;
using System.Drawing;
using System.Windows.Forms;

namespace FlappyBirdGame
{
    public class GameForm : Form
    {
        private readonly System.Windows.Forms.Timer gameTimer;

        private Rectangle bird;
        private int gravity = 2;
        private int velocity;

        private Rectangle pipeTop;
        private Rectangle pipeBottom;
        private int pipeSpeed = 4;
        private int pipeGap = 160;
        private int pipeWidth = 60;

        private int score;
        private bool gameOver;

        private readonly Font hudFont = new Font("Segoe UI", 14, FontStyle.Bold);

        public GameForm()
        {
            DoubleBuffered = true;
            Text = "Flappy Bird - C# WinForms";
            ClientSize = new Size(480, 640);

            ResetGame();

            gameTimer = new System.Windows.Forms.Timer
            {
                Interval = 16 // ~60 FPS
            };
            gameTimer.Tick += OnTick;
            gameTimer.Start();

            KeyDown += OnKeyDown;
        }

        private void ResetGame()
        {
            bird = new Rectangle(100, ClientSize.Height / 2 - 20, 32, 32);
            velocity = 0;

            int pipeX = ClientSize.Width + 50;
            int gapY = new Random().Next(140, ClientSize.Height - 200);
            pipeTop = new Rectangle(pipeX, 0, pipeWidth, gapY);
            pipeBottom = new Rectangle(pipeX, gapY + pipeGap, pipeWidth, ClientSize.Height - (gapY + pipeGap));

            score = 0;
            gameOver = false;
        }

        private void SpawnNewPipes(int xStart)
        {
            int gapY = new Random().Next(120, ClientSize.Height - 220);
            pipeTop = new Rectangle(xStart, 0, pipeWidth, gapY);
            pipeBottom = new Rectangle(xStart, gapY + pipeGap, pipeWidth, ClientSize.Height - (gapY + pipeGap));
        }

        private void OnTick(object? sender, EventArgs e)
        {
            if (gameOver)
            {
                Invalidate();
                return;
            }

            velocity += gravity;
            bird.Y += velocity;

            pipeTop.X -= pipeSpeed;
            pipeBottom.X -= pipeSpeed;

            if (pipeTop.Right < 0)
            {
                SpawnNewPipes(ClientSize.Width + 80);
                score++;
            }

            if (bird.Top <= 0 || bird.Bottom >= ClientSize.Height)
            {
                gameOver = true;
            }

            if (bird.IntersectsWith(pipeTop) || bird.IntersectsWith(pipeBottom))
            {
                gameOver = true;
            }

            Invalidate();
        }

        private void OnKeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                if (gameOver)
                {
                    ResetGame();
                    return;
                }
                velocity = -10;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;

            g.Clear(Color.SkyBlue);

            using var groundBrush = new SolidBrush(Color.ForestGreen);
            g.FillRectangle(groundBrush, 0, ClientSize.Height - 40, ClientSize.Width, 40);

            using var birdBrush = new SolidBrush(Color.Gold);
            g.FillEllipse(birdBrush, bird);

            using var pipeBrush = new SolidBrush(Color.SeaGreen);
            g.FillRectangle(pipeBrush, pipeTop);
            g.FillRectangle(pipeBrush, pipeBottom);

            using var textBrush = new SolidBrush(Color.White);
            g.DrawString($"Skor: {score}", hudFont, textBrush, 10, 10);

            if (gameOver)
            {
                string over = "Oyun Bitti - Space ile yeniden";
                SizeF sz = g.MeasureString(over, hudFont);
                g.DrawString(over, hudFont, textBrush, (ClientSize.Width - sz.Width) / 2, (ClientSize.Height - sz.Height) / 2);
            }
        }
    }
}


