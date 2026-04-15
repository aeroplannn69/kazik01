using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using static System.Formats.Asn1.AsnWriter;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WinFormsApp9   // замените на своё пространство имён
{
    public partial class Form4 : Form
    {
        private Random random = new Random();
        private int totalScore = 0;
        private Image[] diceImages;
        private Form1 _form1;

        public Form4(Form1 form1)
        {
            InitializeComponent();

            // Путь к папке с изображениями
            string imagesPath = Path.Combine(Application.StartupPath, "images");

            try
            {
                diceImages = new Image[6];
                for (int i = 1; i <= 6; i++)
                {
                    string filePath = Path.Combine(imagesPath, $"dice{i}.png");
                    if (File.Exists(filePath))
                        diceImages[i - 1] = Image.FromFile(filePath);
                    else
                        throw new FileNotFoundException($"Файл не найден: {filePath}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки картинок:\n{ex.Message}", "Ошибка");
                // Создаём заглушки, чтобы приложение не упало
                diceImages = new Image[6];
                for (int i = 0; i < 6; i++)
                {
                    var bmp = new Bitmap(50, 50);
                    using (var g = Graphics.FromImage(bmp))
                    {
                        g.Clear(Color.LightGray);
                        g.DrawString($"{i + 1}", Font, Brushes.Black, new PointF(15, 15));
                    }
                    diceImages[i] = bmp;
                }
                return;
            }

            // Настройка NumericUpDown (ставка от 1 до 12)
            numericUpDown1.Minimum = 1;
            numericUpDown1.Maximum = 12;
            numericUpDown1.Value = 6;

            labelScore.Text = $"Очки: {totalScore}";

            // Начальное отображение (обе кости = 1)
            pictureBox1.Image = diceImages[0];
            pictureBox2.Image = diceImages[0];
        }

        // Бросок кубиков
        private void buttonRoll_Click_1(object sender, EventArgs e)
        {
            int dice1 = random.Next(1, 7);
            int dice2 = random.Next(1, 7);
            int sum = dice1 + dice2;

            pictureBox1.Image = diceImages[dice1 - 1];
            pictureBox2.Image = diceImages[dice2 - 1];

            int bet = (int)numericUpDown1.Value;

            int win = 100;
            int percent = 20;
            if (bet <= 4) 
            {
                MessageBox.Show($"че ты как сыкло, ставь больше!");
            }
            else
            {
                if (sum > bet)
                {


                    totalScore += win;
                    totalScore += (totalScore / 100) * percent;
                    MessageBox.Show($"Вы выиграли {win} очков! {sum} > {bet}", "Победа");

                }

                else
                {
                    MessageBox.Show($"Проигрыш. {sum} не превышает {bet}", "Неудача");
                }

                labelScore.Text = $"Очки: {totalScore}";
            }
        }  

        // Возврат в хаб (Form1)
        private void buttonBack_Click_1(object sender, EventArgs e)
        {
            Form1 hub = Application.OpenForms["Form1"] as Form1;
            Form1.SharedData3 = totalScore;
            if (hub != null)
                hub.Show();
            else
                new Form1().Show();

            this.Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        
    }
}