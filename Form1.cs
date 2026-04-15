using System;
using System.Windows.Forms;

namespace WinFormsApp9
{
    public partial class Form1 : Form
    {

        public void UpdateLabel(string text)
        {
            label2.Text = text;



        }

        public void UpdateLabel1(string text)
        {
            label1.Text = text;



        }

        public void UpdateLabel3(string text)
        {
            label3.Text = text;



        }

        public void UpdateLabel4(string text)
        {
            label4.Text = text;



        }

        public void UpdateLabelH(float text)
        {

            label5.Text = SharedDataf.ToString();


        }

        // Статическое поле для обмена данными между формами
        public static int SharedData1 = 0;
        public static int SharedData2 = 0;
        public static float SharedData3 = 0;
        public static int SharedData4 = 0;
        public static int SharedDataf = 0;
        public Form1()
        {
            InitializeComponent();
        }



        private void Form1_Load(object sender, EventArgs e)
        {
            // При загрузке отображаем сохранённые данные (если есть)
            if (!string.IsNullOrEmpty(SharedDataf.ToString()))
            {
                label5.Text = SharedDataf.ToString();
            }
        }

        // Кнопка, открывающая Form2
        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form2 form2 = new Form2(this);
            form2.ShowDialog();      // Ждём закрытия Form2
            this.Show();

            // После закрытия Form2 обновляем label1 из статического поля
            if (!string.IsNullOrEmpty(SharedData2.ToString()))
            {
                label2.Text = SharedData2.ToString();
            }
        }



        private void Form1_Load_1(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form4 form4 = new Form4(this);
            form4.ShowDialog();      // Ждём закрытия Form2
            this.Show();

            // После закрытия Form2 обновляем label1 из статического поля
            if (!string.IsNullOrEmpty(SharedData3.ToString()))
            {
                label3.Text = SharedData3.ToString();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            HorseRacingForm HorseRacingForm = new HorseRacingForm(this);
            HorseRacingForm.ShowDialog();      // Ждём закрытия Form2
            this.Show();

            if (!string.IsNullOrEmpty(SharedData4.ToString()))
            {
                label4.Text = SharedData4.ToString();
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(SharedDataf.ToString()) &&
    string.IsNullOrEmpty(SharedData1.ToString()) &&
    string.IsNullOrEmpty(SharedData2.ToString()) &&
    string.IsNullOrEmpty(SharedData3.ToString()) &&
    string.IsNullOrEmpty(SharedData4.ToString()))
            {
                MessageBox.Show("Нет данных для обновления.");
            }
            else
            {
                SharedDataf = Convert.ToInt32(SharedData1 + SharedData2 + SharedData3 + SharedData4);
                label5.Text = SharedDataf.ToString();
                MessageBox.Show("Лейбл обновлён: " + SharedDataf);

            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}