namespace client
{
    partial class HighScoresPage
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
            highScoresListBox = new ListBox();
            backButton = new Button();
            titleLabel = new Label();
            SuspendLayout();
            // 
            // highScoresListBox
            // 
            highScoresListBox.BackColor = Color.Azure;
            highScoresListBox.ForeColor = Color.SteelBlue;
            highScoresListBox.FormattingEnabled = true;
            highScoresListBox.ItemHeight = 25;
            highScoresListBox.Location = new Point(215, 115);
            highScoresListBox.Name = "highScoresListBox";
            highScoresListBox.Size = new Size(360, 179);
            highScoresListBox.TabIndex = 1;
            highScoresListBox.SelectedIndexChanged += highScoresListBox_SelectedIndexChanged;
            // 
            // backButton
            // 
            backButton.FlatAppearance.BorderColor = Color.SteelBlue;
            backButton.FlatAppearance.BorderSize = 2;
            backButton.FlatStyle = FlatStyle.Flat;
            backButton.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            backButton.ForeColor = Color.SteelBlue;
            backButton.Location = new Point(341, 326);
            backButton.Name = "backButton";
            backButton.Size = new Size(112, 34);
            backButton.TabIndex = 2;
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
            titleLabel.TabIndex = 4;
            titleLabel.Text = "HIGH SCORES";
            titleLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // HighScoresPage
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(800, 450);
            Controls.Add(titleLabel);
            Controls.Add(backButton);
            Controls.Add(highScoresListBox);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "HighScoresPage";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Trivia - High Scores";
            ResumeLayout(false);
        }

        #endregion
        private ListBox highScoresListBox;
        private Button backButton;
        private Label titleLabel;
    }
}