using System;
using System.Windows.Forms;

namespace Star_Game
{
    public partial class Form1 : Form
    {
        int score = 0;
        int time = 30;
        Random r = new Random();
        public Form1()
        {
            InitializeComponent();

            timer1.Enabled = false;
            timer2.Enabled = false;

            button2.Visible = false;

            button1.Click += button1_Click;
            

            
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            score = 0;
            time = 30;

            label2.Text = "0";
            label4.Text = "30";

            button1.Enabled = false;
            button2.Visible = true;

            MoveStar();

            timer1.Start();
            timer2.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            time--;

            label4.Text = "" + time;

            if (time == 0)
            {
                timer1.Stop();
                timer2.Stop();

                button2.Visible = false;
                button1.Enabled = true;

                MessageBox.Show(
                    "Oyunun sonu!\nYekun xal: " + score,
                    "Ulduz toplama",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        private void timer2_Tick(object sender, EventArgs e)
        {

            MoveStar();
        }

        private void MoveStar()
        {
            int maxX = ClientSize.Width - button2.Width;
            int maxY = ClientSize.Height - button2.Height;

            int minY = Math.Min(140, maxY);

            int x = r.Next(0, maxX + 1);
            int y = r.Next(minY, maxY + 1);

            button2.Location = new System.Drawing.Point(x, y);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            score++;
            label2.Text = score.ToString();
            MoveStar();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
