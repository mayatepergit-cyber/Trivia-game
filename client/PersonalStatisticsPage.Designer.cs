namespace client
{
    partial class PersonalStatisticsPage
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
            gamesLabel = new Label();
            correctAnswersLabel = new Label();
            totalAnswersLabel = new Label();
            averageTimeLabel = new Label();
            backButton = new Button();
            titleLabel = new Label();
            SuspendLayout();
            // 
            // gamesLabel
            // 
            gamesLabel.AutoSize = true;
            gamesLabel.Font = new Font("Segoe UI", 12F);
            gamesLabel.ForeColor = Color.MidnightBlue;
            gamesLabel.Location = new Point(318, 97);
            gamesLabel.Name = "gamesLabel";
            gamesLabel.Size = new Size(176, 32);
            gamesLabel.TabIndex = 1;
            gamesLabel.Text = "Games played: ";
            // 
            // correctAnswersLabel
            // 
            correctAnswersLabel.AutoSize = true;
            correctAnswersLabel.Font = new Font("Segoe UI", 12F);
            correctAnswersLabel.ForeColor = Color.MidnightBlue;
            correctAnswersLabel.Location = new Point(303, 154);
            correctAnswersLabel.Name = "correctAnswersLabel";
            correctAnswersLabel.Size = new Size(194, 32);
            correctAnswersLabel.TabIndex = 2;
            correctAnswersLabel.Text = "Correct answers: ";
            // 
            // totalAnswersLabel
            // 
            totalAnswersLabel.AutoSize = true;
            totalAnswersLabel.Font = new Font("Segoe UI", 12F);
            totalAnswersLabel.ForeColor = Color.MidnightBlue;
            totalAnswersLabel.Location = new Point(306, 221);
            totalAnswersLabel.Name = "totalAnswersLabel";
            totalAnswersLabel.Size = new Size(175, 32);
            totalAnswersLabel.TabIndex = 3;
            totalAnswersLabel.Text = " Total answers: ";
            // 
            // averageTimeLabel
            // 
            averageTimeLabel.AutoSize = true;
            averageTimeLabel.Font = new Font("Segoe UI", 12F);
            averageTimeLabel.ForeColor = Color.MidnightBlue;
            averageTimeLabel.Location = new Point(262, 282);
            averageTimeLabel.Name = "averageTimeLabel";
            averageTimeLabel.Size = new Size(249, 32);
            averageTimeLabel.TabIndex = 4;
            averageTimeLabel.Text = "Average answer time: ";
            // 
            // backButton
            // 
            backButton.FlatAppearance.BorderColor = Color.SteelBlue;
            backButton.FlatAppearance.BorderSize = 2;
            backButton.FlatStyle = FlatStyle.Flat;
            backButton.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            backButton.ForeColor = Color.SteelBlue;
            backButton.Location = new Point(350, 353);
            backButton.Name = "backButton";
            backButton.Size = new Size(112, 34);
            backButton.TabIndex = 5;
            backButton.Text = "Back";
            backButton.UseVisualStyleBackColor = true;
            backButton.Click += backButton_Click;
            // 
            // titleLabel
            // 
            titleLabel.Anchor = AnchorStyles.Top;
            titleLabel.Font = new Font("Perpetua Titling MT", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            titleLabel.ForeColor = Color.SteelBlue;
            titleLabel.Location = new Point(0, 3);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(800, 65);
            titleLabel.TabIndex = 6;
            titleLabel.Text = "PERSONAL STATISTICS";
            titleLabel.TextAlign = ContentAlignment.MiddleCenter;
            titleLabel.Click += titleLabel_Click;
            // 
            // PersonalStatisticsPage
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(800, 450);
            Controls.Add(titleLabel);
            Controls.Add(backButton);
            Controls.Add(averageTimeLabel);
            Controls.Add(totalAnswersLabel);
            Controls.Add(correctAnswersLabel);
            Controls.Add(gamesLabel);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "PersonalStatisticsPage";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Trivia - Personal Statistics";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label gamesLabel;
        private Label correctAnswersLabel;
        private Label totalAnswersLabel;
        private Label averageTimeLabel;
        private Button backButton;
        private Label titleLabel;
    }
}