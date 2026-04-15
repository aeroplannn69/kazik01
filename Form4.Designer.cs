namespace WinFormsApp9
{
    partial class Form4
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form4));
            buttonBack = new Button();
            buttonRoll = new Button();
            labelScore = new Label();
            numericUpDown1 = new NumericUpDown();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // buttonBack
            // 
            buttonBack.Location = new Point(12, 12);
            buttonBack.Name = "buttonBack";
            buttonBack.Size = new Size(75, 23);
            buttonBack.TabIndex = 0;
            buttonBack.Text = "ВЫХОД";
            buttonBack.UseVisualStyleBackColor = true;
            buttonBack.Click += buttonBack_Click_1;
            // 
            // buttonRoll
            // 
            buttonRoll.Location = new Point(12, 501);
            buttonRoll.Name = "buttonRoll";
            buttonRoll.Size = new Size(120, 23);
            buttonRoll.TabIndex = 1;
            buttonRoll.Text = "крутани ништяк";
            buttonRoll.UseVisualStyleBackColor = true;
            buttonRoll.Click += buttonRoll_Click_1;
            // 
            // labelScore
            // 
            labelScore.AutoSize = true;
            labelScore.Location = new Point(665, 9);
            labelScore.Name = "labelScore";
            labelScore.Size = new Size(31, 15);
            labelScore.TabIndex = 2;
            labelScore.Text = "счет";
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(12, 460);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(120, 23);
            numericUpDown1.TabIndex = 3;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(144, 181);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(202, 202);
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Location = new Point(417, 181);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(207, 202);
            pictureBox2.TabIndex = 5;
            pictureBox2.TabStop = false;
            // 
            // Form4
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(738, 554);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(numericUpDown1);
            Controls.Add(labelScore);
            Controls.Add(buttonRoll);
            Controls.Add(buttonBack);
            Name = "Form4";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form4";
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonBack;
        private Button buttonRoll;
        private Label labelScore;
        private NumericUpDown numericUpDown1;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
    }
}