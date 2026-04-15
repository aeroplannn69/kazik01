using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp9
{
    public partial class HorseRacingForm : Form
    {
        private readonly Form1 _form1;
        private PictureBox[] horses;
        private int[] places;
        private System.Windows.Forms.Timer raceTimer;
        private readonly Random random = new Random();
        private int finishLineX;
        private bool raceInProgress;
        private int selectedHorseIndex = -1;
        private int betAmount;
        private bool betPlaced;
        private int finishedCount;
        private int score;

        public HorseRacingForm(Form1 form1)
        {
            InitializeComponent();
            _form1 = form1;
            SetupUI();
            SetupRace();
        }

        private void SetupUI()
        {
            if (comboBoxHorse.Items.Count == 0)
            {
                for (int i = 1; i <= 7; i++)
                    comboBoxHorse.Items.Add($"Лошадь {i}");
                comboBoxHorse.SelectedIndex = 0;
            }

            numericUpDownBet.Minimum = 1;
            numericUpDownBet.Maximum = 1000;
            numericUpDownBet.Value = 10;

            labelWinner.Text = "Победитель: -";
            labelWinnings.Text = "Выигрыш: 0";
        }

        private void SetupRace()
        {
            horses = new[] { horse1, horse2, horse3, horse4, horse5, horse6, horse7 };
            places = new int[7];

            raceTimer = new System.Windows.Forms.Timer { Interval = 50 };
            raceTimer.Tick += RaceTimer_Tick;

            finishLineX = ClientSize.Width - 100;

            buttonPlaceBet.Click += ButtonPlaceBet_Click;
            buttonStartRace.Click += ButtonStartRace_Click;
            buttonBackToHub.Click += ButtonBackToHub_Click;
        }

        private void ButtonPlaceBet_Click(object sender, EventArgs e)
        {
            if (raceInProgress)
            {
                MessageBox.Show("Гонка уже идёт, ставки нельзя изменить.");
                return;
            }
            if (comboBoxHorse.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите лошадь из списка.");
                return;
            }

            selectedHorseIndex = comboBoxHorse.SelectedIndex;
            betAmount = (int)numericUpDownBet.Value;
            betPlaced = true;
            MessageBox.Show($"Ставка: {comboBoxHorse.SelectedItem} на {betAmount} очков.");
        }

        private void ButtonStartRace_Click(object sender, EventArgs e)
        {
            if (!betPlaced)
            {
                MessageBox.Show("Сначала сделайте ставку!");
                return;
            }
            if (raceInProgress) return;

            // Сброс
            for (int i = 0; i < horses.Length; i++)
            {
                horses[i].Left = 20;
                places[i] = 0;
            }

            finishedCount = 0;
            raceInProgress = true;
            buttonStartRace.Enabled = false;
            buttonPlaceBet.Enabled = false;
            raceTimer.Start();
        }

        private void RaceTimer_Tick(object sender, EventArgs e)
        {
            bool allFinished = true;

            for (int i = 0; i < horses.Length; i++)
            {
                if (places[i] == 0)
                {
                    allFinished = false;
                    horses[i].Left += random.Next(5, 25);

                    if (horses[i].Left >= finishLineX)
                    {
                        horses[i].Left = finishLineX;
                        places[i] = ++finishedCount; // 1-е, 2-е, 3-е место...
                    }
                }
            }

            if (allFinished)
                FinishRace();
        }

        private void FinishRace()
        {
            raceTimer.Stop();
            raceInProgress = false;
            buttonStartRace.Enabled = true;
            buttonPlaceBet.Enabled = true;

            // Определяем победителя
            int winnerIndex = Array.IndexOf(places, 1);
            string winner = winnerIndex >= 0 ? $"Лошадь {winnerIndex + 1}" : "не определён";
            labelWinner.Text = $"Победитель: {winner}";

            // Считаем выигрыш (целые числа)
            int winnings = CalculateWinnings();
            score += winnings;

            labelWinnings.Text = $"Выигрыш: {winnings}";
            label1.Text = $"Счёт: {score}";

            MessageBox.Show($"Гонка завершена!\n{winner} победила.\nВаш выигрыш: {winnings}");

            Form1.SharedData4 = score;
            betPlaced = false;
        }

        // Расчёт выигрыша: только целые числа
        private int CalculateWinnings()
        {
            if (!betPlaced || selectedHorseIndex < 0 || selectedHorseIndex >= places.Length)
                return 0;

            int place = places[selectedHorseIndex];
            return place switch
            {
                1 => betAmount + betAmount * 30 / 100,  // +30%
                2 => betAmount + betAmount * 15 / 100,  // +15%
                3 => betAmount + betAmount * 5 / 100,   // +5%
                _ => 0                                   // 4-7 место: проигрыш
            };
        }

        private void ButtonBackToHub_Click(object sender, EventArgs e)
        {
            raceTimer?.Stop();
            _form1.UpdateLabelH(score);
            Close();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            finishLineX = ClientSize.Width - 100;
        }

        // Пустые обработчики (если нужны дизайнеру)
        private void pictureBox5_Click(object sender, EventArgs e) { }
        private void HorseRacingForm_Load(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }

        private void buttonBackToHub_Click_1(object sender, EventArgs e)
        {
            Form1 hub = Application.OpenForms["Form1"] as Form1;
            Form1.SharedData3 = score;
            if (hub != null)
                hub.Show();
            else
                new Form1().Show();

            this.Close();
        }
    }
}