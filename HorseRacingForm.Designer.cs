namespace WinFormsApp9
{
    partial class HorseRacingForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HorseRacingForm));
            horse1 = new PictureBox();
            horse2 = new PictureBox();
            horse3 = new PictureBox();
            horse4 = new PictureBox();
            horse5 = new PictureBox();
            horse6 = new PictureBox();
            horse7 = new PictureBox();
            comboBoxHorse = new ComboBox();
            numericUpDownBet = new NumericUpDown();
            buttonStartRace = new Button();
            buttonBackToHub = new Button();
            buttonPlaceBet = new Button();
            labelWinnings = new Label();
            labelWinner = new Label();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)horse1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)horse2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)horse3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)horse4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)horse5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)horse6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)horse7).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownBet).BeginInit();
            SuspendLayout();
            // 
            // horse1
            // 
            horse1.BackColor = Color.Transparent;
            horse1.BackgroundImage = (Image)resources.GetObject("horse1.BackgroundImage");
            horse1.Location = new Point(48, 48);
            horse1.Name = "horse1";
            horse1.Size = new Size(85, 50);
            horse1.TabIndex = 0;
            horse1.TabStop = false;
            // 
            // horse2
            // 
            horse2.BackColor = Color.Transparent;
            horse2.BackgroundImage = (Image)resources.GetObject("horse2.BackgroundImage");
            horse2.Location = new Point(47, 126);
            horse2.Name = "horse2";
            horse2.Size = new Size(85, 50);
            horse2.TabIndex = 1;
            horse2.TabStop = false;
            // 
            // horse3
            // 
            horse3.BackColor = Color.Transparent;
            horse3.BackgroundImage = (Image)resources.GetObject("horse3.BackgroundImage");
            horse3.Location = new Point(48, 194);
            horse3.Name = "horse3";
            horse3.Size = new Size(85, 50);
            horse3.TabIndex = 2;
            horse3.TabStop = false;
            // 
            // horse4
            // 
            horse4.BackColor = Color.Transparent;
            horse4.BackgroundImage = (Image)resources.GetObject("horse4.BackgroundImage");
            horse4.Location = new Point(48, 275);
            horse4.Name = "horse4";
            horse4.Size = new Size(85, 50);
            horse4.TabIndex = 3;
            horse4.TabStop = false;
            // 
            // horse5
            // 
            horse5.BackColor = Color.Transparent;
            horse5.BackgroundImage = (Image)resources.GetObject("horse5.BackgroundImage");
            horse5.Location = new Point(47, 348);
            horse5.Name = "horse5";
            horse5.Size = new Size(85, 50);
            horse5.TabIndex = 4;
            horse5.TabStop = false;
            horse5.Click += pictureBox5_Click;
            // 
            // horse6
            // 
            horse6.BackColor = Color.Transparent;
            horse6.BackgroundImage = (Image)resources.GetObject("horse6.BackgroundImage");
            horse6.Location = new Point(48, 423);
            horse6.Name = "horse6";
            horse6.Size = new Size(85, 50);
            horse6.TabIndex = 5;
            horse6.TabStop = false;
            // 
            // horse7
            // 
            horse7.BackColor = Color.Transparent;
            horse7.BackgroundImage = (Image)resources.GetObject("horse7.BackgroundImage");
            horse7.Location = new Point(47, 498);
            horse7.Name = "horse7";
            horse7.Size = new Size(85, 50);
            horse7.TabIndex = 6;
            horse7.TabStop = false;
            // 
            // comboBoxHorse
            // 
            comboBoxHorse.BackColor = Color.SandyBrown;
            comboBoxHorse.FormattingEnabled = true;
            comboBoxHorse.Location = new Point(47, 601);
            comboBoxHorse.Name = "comboBoxHorse";
            comboBoxHorse.Size = new Size(121, 23);
            comboBoxHorse.TabIndex = 7;
            // 
            // numericUpDownBet
            // 
            numericUpDownBet.BackColor = Color.SandyBrown;
            numericUpDownBet.Location = new Point(48, 572);
            numericUpDownBet.Name = "numericUpDownBet";
            numericUpDownBet.Size = new Size(120, 23);
            numericUpDownBet.TabIndex = 8;
            // 
            // buttonStartRace
            // 
            buttonStartRace.BackColor = Color.SandyBrown;
            buttonStartRace.Location = new Point(128, 630);
            buttonStartRace.Name = "buttonStartRace";
            buttonStartRace.Size = new Size(75, 23);
            buttonStartRace.TabIndex = 9;
            buttonStartRace.Text = "кчау";
            buttonStartRace.UseVisualStyleBackColor = false;
            // 
            // buttonBackToHub
            // 
            buttonBackToHub.BackColor = Color.Salmon;
            buttonBackToHub.Location = new Point(1115, 5);
            buttonBackToHub.Name = "buttonBackToHub";
            buttonBackToHub.Size = new Size(78, 23);
            buttonBackToHub.TabIndex = 10;
            buttonBackToHub.Text = "Выход наху";
            buttonBackToHub.UseVisualStyleBackColor = false;
            buttonBackToHub.Click += buttonBackToHub_Click_1;
            // 
            // buttonPlaceBet
            // 
            buttonPlaceBet.BackColor = Color.SandyBrown;
            buttonPlaceBet.Location = new Point(47, 630);
            buttonPlaceBet.Name = "buttonPlaceBet";
            buttonPlaceBet.Size = new Size(75, 23);
            buttonPlaceBet.TabIndex = 11;
            buttonPlaceBet.Text = "ставка";
            buttonPlaceBet.UseVisualStyleBackColor = false;
            // 
            // labelWinnings
            // 
            labelWinnings.AutoSize = true;
            labelWinnings.BackColor = Color.Transparent;
            labelWinnings.Location = new Point(678, 13);
            labelWinnings.Name = "labelWinnings";
            labelWinnings.Size = new Size(84, 15);
            labelWinnings.TabIndex = 12;
            labelWinnings.Text = "кеш с победы";
            // 
            // labelWinner
            // 
            labelWinner.AutoSize = true;
            labelWinner.BackColor = Color.Transparent;
            labelWinner.Location = new Point(277, 13);
            labelWinner.Name = "labelWinner";
            labelWinner.Size = new Size(40, 15);
            labelWinner.TabIndex = 13;
            labelWinner.Text = "винер";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Location = new Point(19, 9);
            label1.Name = "label1";
            label1.Size = new Size(103, 15);
            label1.TabIndex = 14;
            label1.Text = "общий выйгрыш";
            label1.Click += label1_Click;
            // 
            // HorseRacingForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1205, 652);
            Controls.Add(label1);
            Controls.Add(labelWinner);
            Controls.Add(labelWinnings);
            Controls.Add(buttonPlaceBet);
            Controls.Add(buttonBackToHub);
            Controls.Add(buttonStartRace);
            Controls.Add(numericUpDownBet);
            Controls.Add(comboBoxHorse);
            Controls.Add(horse7);
            Controls.Add(horse6);
            Controls.Add(horse5);
            Controls.Add(horse4);
            Controls.Add(horse3);
            Controls.Add(horse2);
            Controls.Add(horse1);
            Name = "HorseRacingForm";
            Text = "HorseRacingForm";
            Load += HorseRacingForm_Load;
            ((System.ComponentModel.ISupportInitialize)horse1).EndInit();
            ((System.ComponentModel.ISupportInitialize)horse2).EndInit();
            ((System.ComponentModel.ISupportInitialize)horse3).EndInit();
            ((System.ComponentModel.ISupportInitialize)horse4).EndInit();
            ((System.ComponentModel.ISupportInitialize)horse5).EndInit();
            ((System.ComponentModel.ISupportInitialize)horse6).EndInit();
            ((System.ComponentModel.ISupportInitialize)horse7).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownBet).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox horse1;
        private PictureBox horse2;
        private PictureBox horse3;
        private PictureBox horse4;
        private PictureBox horse5;
        private PictureBox horse6;
        private PictureBox horse7;
        private ComboBox comboBoxHorse;
        private NumericUpDown numericUpDownBet;
        private Button buttonStartRace;
        private Button buttonBackToHub;
        private Button buttonPlaceBet;
        private Label labelWinnings;
        private Label labelWinner;
        private Label label1;
    }
}