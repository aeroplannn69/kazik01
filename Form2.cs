using System;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

namespace WinFormsApp9
{
    public partial class Form2 : Form

    {
        private Form1 _form1;

        private System.Windows.Forms.Timer animationTimer;
        private Random random = new Random();
        private int ticks = 0;
        private int maxTicks = 25;
        private Image[] slotImages;
        private int score = 100;
        private int btt_click = 0;
        private int staf = 0;


        public Form2(Form1 form1)
        {

            InitializeComponent();
            _form1 = form1;
            slotImages = new Image[]
            {
                Image.FromFile("cherry.png"),
                Image.FromFile("lemon.png"),
                Image.FromFile("orange.png")
            };


            animationTimer = new System.Windows.Forms.Timer();
            animationTimer.Interval = 100;
            animationTimer.Tick += AnimationTimer_Tick;



            label1.Text = score.ToString();
            _form1.UpdateLabel(score.ToString());
        }

        // Пример кнопки, которая передаёт данные в Form1
        private void buttonUpdateLabel_Click(object sender, EventArgs e)
        {
            //Form1.SharedDataf = "Новый текст из Form2";
            //MessageBox.Show("Данные сохранены в SharedData");
        }

        // Ваш игровой метод (AnimationTimer_Tick) – добавляем передачу данных при выигрыше
        private void AnimationTimer_Tick(object sender, EventArgs e)
        {
            int idx4 = random.Next(slotImages.Length);
            int idx5 = random.Next(slotImages.Length);
            int idx6 = random.Next(slotImages.Length);

            if ((btt_click <= 10 && btt_click % 4 == 0) || score <= -1000)
            {
                while (idx4 != idx5 && idx5 != idx6 && idx4 != idx6)
                {
                    idx4 = random.Next(slotImages.Length);
                    idx5 = random.Next(slotImages.Length);
                    idx6 = random.Next(slotImages.Length);
                }
            }

            pictureBox4.Image = slotImages[idx4];
            pictureBox5.Image = slotImages[idx5];
            pictureBox6.Image = slotImages[idx6];

            pictureBox4.Tag = idx4;
            pictureBox5.Tag = idx5;
            pictureBox6.Tag = idx6;

            ticks++;
            if (ticks >= maxTicks)
            {
                animationTimer.Stop();
                button2.Enabled = true;

                if ((int)pictureBox4.Tag == (int)pictureBox5.Tag &&
                    (int)pictureBox5.Tag == (int)pictureBox6.Tag &&
                    (int)pictureBox4.Tag == (int)pictureBox6.Tag)
                {
                    score += 100 * staf;
                    label1.Text = score.ToString();
                    _form1.UpdateLabel(score.ToString());

                    // Передаём результат в Form1 через статическое поле
                    Form1.SharedData2 = score;
                }
                else
                {
                    score -= 100 * staf;
                    label1.Text = score.ToString();
                    _form1.UpdateLabel(score.ToString());
                }
            }


        }

        private void button2_Click_1(object sender, EventArgs e)
        {

            if (staf <= 0)
            {
                MessageBox.Show($"коофициент ставки не может быть меньше нуля");

            }
            else
            {
                btt_click++;
                if (animationTimer.Enabled) return;

                ticks = 0;
                animationTimer.Start();
                button2.Enabled = false;
                _form1.UpdateLabel(score.ToString());

            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form1 hub = Application.OpenForms["Form1"] as Form1;
            Form1.SharedData2 = score;
            if (hub != null)
                hub.Show();
            else
                new Form1().Show();

            this.Close();
        }
        private void button4_Click(object sender, EventArgs e)
        {

            staf = staf + 1;
            label2.Text = staf.ToString();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            staf = staf - 1;
            label2.Text = staf.ToString();
        }
    }
}