namespace client
{
    partial class CreateRoomPage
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
            roomNameLabel = new Label();
            roomNameTextBox = new TextBox();
            maxPlayersTextBox = new TextBox();
            questionCountTextBox = new TextBox();
            timePerQuestionTextBox = new TextBox();
            timePerQuestionLabel = new Label();
            questionCountLabel = new Label();
            maxPlayersLabel = new Label();
            createButton = new Button();
            backButton = new Button();
            titleLabel = new Label();
            SuspendLayout();
            // 
            // roomNameLabel
            // 
            roomNameLabel.AutoSize = true;
            roomNameLabel.Font = new Font("Segoe UI", 12F);
            roomNameLabel.ForeColor = Color.SteelBlue;
            roomNameLabel.Location = new Point(208, 92);
            roomNameLabel.Name = "roomNameLabel";
            roomNameLabel.Size = new Size(148, 32);
            roomNameLabel.TabIndex = 2;
            roomNameLabel.Text = "Room name:";
            // 
            // roomNameTextBox
            // 
            roomNameTextBox.Location = new Point(457, 95);
            roomNameTextBox.Name = "roomNameTextBox";
            roomNameTextBox.Size = new Size(150, 31);
            roomNameTextBox.TabIndex = 6;
            // 
            // maxPlayersTextBox
            // 
            maxPlayersTextBox.Location = new Point(457, 153);
            maxPlayersTextBox.Name = "maxPlayersTextBox";
            maxPlayersTextBox.Size = new Size(150, 31);
            maxPlayersTextBox.TabIndex = 7;
            // 
            // questionCountTextBox
            // 
            questionCountTextBox.Location = new Point(457, 215);
            questionCountTextBox.Name = "questionCountTextBox";
            questionCountTextBox.Size = new Size(150, 31);
            questionCountTextBox.TabIndex = 8;
            // 
            // timePerQuestionTextBox
            // 
            timePerQuestionTextBox.Location = new Point(457, 277);
            timePerQuestionTextBox.Name = "timePerQuestionTextBox";
            timePerQuestionTextBox.Size = new Size(150, 31);
            timePerQuestionTextBox.TabIndex = 9;
            // 
            // timePerQuestionLabel
            // 
            timePerQuestionLabel.AutoSize = true;
            timePerQuestionLabel.Font = new Font("Segoe UI", 12F);
            timePerQuestionLabel.ForeColor = Color.SteelBlue;
            timePerQuestionLabel.Location = new Point(208, 274);
            timePerQuestionLabel.Name = "timePerQuestionLabel";
            timePerQuestionLabel.Size = new Size(214, 32);
            timePerQuestionLabel.TabIndex = 10;
            timePerQuestionLabel.Text = "Time per question:";
            // 
            // questionCountLabel
            // 
            questionCountLabel.AutoSize = true;
            questionCountLabel.Font = new Font("Segoe UI", 12F);
            questionCountLabel.ForeColor = Color.SteelBlue;
            questionCountLabel.Location = new Point(208, 212);
            questionCountLabel.Name = "questionCountLabel";
            questionCountLabel.Size = new Size(184, 32);
            questionCountLabel.TabIndex = 11;
            questionCountLabel.Text = "Question count:";
            // 
            // maxPlayersLabel
            // 
            maxPlayersLabel.AutoSize = true;
            maxPlayersLabel.Font = new Font("Segoe UI", 12F);
            maxPlayersLabel.ForeColor = Color.SteelBlue;
            maxPlayersLabel.Location = new Point(208, 150);
            maxPlayersLabel.Name = "maxPlayersLabel";
            maxPlayersLabel.Size = new Size(146, 32);
            maxPlayersLabel.TabIndex = 12;
            maxPlayersLabel.Text = "Max players:";
            // 
            // createButton
            // 
            createButton.FlatAppearance.BorderColor = Color.SteelBlue;
            createButton.FlatAppearance.BorderSize = 2;
            createButton.FlatStyle = FlatStyle.Flat;
            createButton.Font = new Font("Segoe UI Semibold", 9F);
            createButton.ForeColor = Color.SteelBlue;
            createButton.Location = new Point(302, 358);
            createButton.Name = "createButton";
            createButton.Size = new Size(112, 34);
            createButton.TabIndex = 13;
            createButton.Text = "Create";
            createButton.UseVisualStyleBackColor = true;
            createButton.Click += createButton_Click;
            // 
            // backButton
            // 
            backButton.FlatAppearance.BorderColor = Color.SteelBlue;
            backButton.FlatAppearance.BorderSize = 2;
            backButton.FlatStyle = FlatStyle.Flat;
            backButton.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            backButton.ForeColor = Color.SteelBlue;
            backButton.Location = new Point(431, 358);
            backButton.Name = "backButton";
            backButton.Size = new Size(112, 34);
            backButton.TabIndex = 14;
            backButton.Text = "Back";
            backButton.UseVisualStyleBackColor = true;
            backButton.Click += backButton_Click_1;
            // 
            // titleLabel
            // 
            titleLabel.Anchor = AnchorStyles.Top;
            titleLabel.Font = new Font("Perpetua Titling MT", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            titleLabel.ForeColor = Color.SteelBlue;
            titleLabel.Location = new Point(0, 3);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(800, 65);
            titleLabel.TabIndex = 15;
            titleLabel.Text = "CREATE ROOM";
            titleLabel.TextAlign = ContentAlignment.MiddleCenter;
            titleLabel.Click += titleLabel_Click;
            // 
            // CreateRoomPage
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(800, 450);
            Controls.Add(titleLabel);
            Controls.Add(backButton);
            Controls.Add(createButton);
            Controls.Add(maxPlayersLabel);
            Controls.Add(questionCountLabel);
            Controls.Add(timePerQuestionLabel);
            Controls.Add(timePerQuestionTextBox);
            Controls.Add(questionCountTextBox);
            Controls.Add(maxPlayersTextBox);
            Controls.Add(roomNameTextBox);
            Controls.Add(roomNameLabel);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "CreateRoomPage";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Trivia - Create Room";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label roomNameLabel;
        private TextBox roomNameTextBox;
        private TextBox maxPlayersTextBox;
        private TextBox questionCountTextBox;
        private TextBox timePerQuestionTextBox;
        private Label timePerQuestionLabel;
        private Label questionCountLabel;
        private Label maxPlayersLabel;
        private Button createButton;
        private Button backButton;
        private Label titleLabel;
    }
}