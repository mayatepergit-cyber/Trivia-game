namespace client
{
    partial class JoinRoomPage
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
            roomsListBox = new ListBox();
            titleLabel = new Label();
            backButton = new Button();
            joinButton = new Button();
            SuspendLayout();
            // 
            // roomsListBox
            // 
            roomsListBox.BackColor = Color.Azure;
            roomsListBox.ForeColor = Color.SteelBlue;
            roomsListBox.FormattingEnabled = true;
            roomsListBox.ItemHeight = 25;
            roomsListBox.Location = new Point(126, 113);
            roomsListBox.Name = "roomsListBox";
            roomsListBox.Size = new Size(554, 179);
            roomsListBox.TabIndex = 3;
            // 
            // titleLabel
            // 
            titleLabel.Anchor = AnchorStyles.Top;
            titleLabel.Font = new Font("Perpetua Titling MT", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            titleLabel.ForeColor = Color.SteelBlue;
            titleLabel.Location = new Point(0, 3);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(800, 65);
            titleLabel.TabIndex = 18;
            titleLabel.Text = "JOIN ROOM";
            titleLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // backButton
            // 
            backButton.FlatAppearance.BorderColor = Color.SteelBlue;
            backButton.FlatAppearance.BorderSize = 2;
            backButton.FlatStyle = FlatStyle.Flat;
            backButton.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            backButton.ForeColor = Color.SteelBlue;
            backButton.Location = new Point(423, 335);
            backButton.Name = "backButton";
            backButton.Size = new Size(112, 34);
            backButton.TabIndex = 17;
            backButton.Text = "Back";
            backButton.UseVisualStyleBackColor = true;
            backButton.Click += backButton_Click;
            // 
            // joinButton
            // 
            joinButton.FlatAppearance.BorderColor = Color.SteelBlue;
            joinButton.FlatAppearance.BorderSize = 2;
            joinButton.FlatStyle = FlatStyle.Flat;
            joinButton.Font = new Font("Segoe UI Semibold", 9F);
            joinButton.ForeColor = Color.SteelBlue;
            joinButton.Location = new Point(268, 335);
            joinButton.Name = "joinButton";
            joinButton.Size = new Size(112, 34);
            joinButton.TabIndex = 15;
            joinButton.Text = "Join";
            joinButton.UseVisualStyleBackColor = true;
            joinButton.Click += joinButton_Click;
            // 
            // JoinRoomPage
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(800, 450);
            Controls.Add(titleLabel);
            Controls.Add(backButton);
            Controls.Add(joinButton);
            Controls.Add(roomsListBox);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "JoinRoomPage";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Trivia - Join Room";
            ResumeLayout(false);
        }

        #endregion
        private ListBox roomsListBox;
        private Label titleLabel;
        private Button backButton;
        private Button joinButton;
    }
}