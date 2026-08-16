namespace client
{
    partial class MainMenuPage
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
            titleLabel = new Label();
            personalStatsButton = new Button();
            logoutButton = new Button();
            joinRoomButton = new Button();
            highScoresButton = new Button();
            menuTableLayoutPanel = new TableLayoutPanel();
            createRoomButton = new Button();
            menuTableLayoutPanel.SuspendLayout();
            SuspendLayout();
            // 
            // titleLabel
            // 
            titleLabel.Anchor = AnchorStyles.Top;
            titleLabel.Font = new Font("Perpetua Titling MT", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            titleLabel.ForeColor = Color.SteelBlue;
            titleLabel.Location = new Point(0, 0);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(800, 65);
            titleLabel.TabIndex = 3;
            titleLabel.Text = "MAIN MENU";
            titleLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // personalStatsButton
            // 
            personalStatsButton.Dock = DockStyle.Fill;
            personalStatsButton.FlatAppearance.BorderColor = Color.SteelBlue;
            personalStatsButton.FlatAppearance.BorderSize = 2;
            personalStatsButton.FlatStyle = FlatStyle.Flat;
            personalStatsButton.Font = new Font("Segoe UI Semibold", 12F);
            personalStatsButton.ForeColor = Color.SteelBlue;
            personalStatsButton.Location = new Point(20, 119);
            personalStatsButton.Margin = new Padding(20, 10, 20, 10);
            personalStatsButton.Name = "personalStatsButton";
            personalStatsButton.Size = new Size(278, 89);
            personalStatsButton.TabIndex = 16;
            personalStatsButton.Text = "Personal Statistics";
            personalStatsButton.UseVisualStyleBackColor = true;
            personalStatsButton.Click += personalStatsButton_Click;
            // 
            // logoutButton
            // 
            menuTableLayoutPanel.SetColumnSpan(logoutButton, 2);
            logoutButton.Dock = DockStyle.Fill;
            logoutButton.FlatAppearance.BorderColor = Color.SteelBlue;
            logoutButton.FlatAppearance.BorderSize = 2;
            logoutButton.FlatStyle = FlatStyle.Flat;
            logoutButton.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            logoutButton.ForeColor = Color.SteelBlue;
            logoutButton.Location = new Point(20, 228);
            logoutButton.Margin = new Padding(20, 10, 20, 10);
            logoutButton.Name = "logoutButton";
            logoutButton.Size = new Size(597, 89);
            logoutButton.TabIndex = 20;
            logoutButton.Text = "Logout";
            logoutButton.UseVisualStyleBackColor = true;
            logoutButton.Click += logoutButton_Click;
            // 
            // joinRoomButton
            // 
            joinRoomButton.Dock = DockStyle.Fill;
            joinRoomButton.FlatAppearance.BorderColor = Color.SteelBlue;
            joinRoomButton.FlatAppearance.BorderSize = 2;
            joinRoomButton.FlatStyle = FlatStyle.Flat;
            joinRoomButton.Font = new Font("Segoe UI Semibold", 12F);
            joinRoomButton.ForeColor = Color.SteelBlue;
            joinRoomButton.Location = new Point(338, 10);
            joinRoomButton.Margin = new Padding(20, 10, 20, 10);
            joinRoomButton.Name = "joinRoomButton";
            joinRoomButton.Size = new Size(279, 89);
            joinRoomButton.TabIndex = 17;
            joinRoomButton.Text = "Join room";
            joinRoomButton.UseVisualStyleBackColor = true;
            joinRoomButton.Click += joinRoomButton_Click;
            // 
            // highScoresButton
            // 
            highScoresButton.Dock = DockStyle.Fill;
            highScoresButton.FlatAppearance.BorderColor = Color.SteelBlue;
            highScoresButton.FlatAppearance.BorderSize = 2;
            highScoresButton.FlatStyle = FlatStyle.Flat;
            highScoresButton.Font = new Font("Segoe UI Semibold", 12F);
            highScoresButton.ForeColor = Color.SteelBlue;
            highScoresButton.Location = new Point(338, 119);
            highScoresButton.Margin = new Padding(20, 10, 20, 10);
            highScoresButton.Name = "highScoresButton";
            highScoresButton.Size = new Size(279, 89);
            highScoresButton.TabIndex = 19;
            highScoresButton.Text = "High Scores";
            highScoresButton.UseVisualStyleBackColor = true;
            highScoresButton.Click += highScoresButton_Click;
            // 
            // menuTableLayoutPanel
            // 
            menuTableLayoutPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            menuTableLayoutPanel.ColumnCount = 2;
            menuTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            menuTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            menuTableLayoutPanel.Controls.Add(createRoomButton, 0, 0);
            menuTableLayoutPanel.Controls.Add(highScoresButton, 1, 1);
            menuTableLayoutPanel.Controls.Add(joinRoomButton, 1, 0);
            menuTableLayoutPanel.Controls.Add(logoutButton, 0, 2);
            menuTableLayoutPanel.Controls.Add(personalStatsButton, 0, 1);
            menuTableLayoutPanel.Location = new Point(78, 84);
            menuTableLayoutPanel.Name = "menuTableLayoutPanel";
            menuTableLayoutPanel.RowCount = 3;
            menuTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            menuTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            menuTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            menuTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            menuTableLayoutPanel.Size = new Size(637, 327);
            menuTableLayoutPanel.TabIndex = 21;
            // 
            // createRoomButton
            // 
            createRoomButton.Dock = DockStyle.Fill;
            createRoomButton.FlatAppearance.BorderColor = Color.SteelBlue;
            createRoomButton.FlatAppearance.BorderSize = 2;
            createRoomButton.FlatStyle = FlatStyle.Flat;
            createRoomButton.Font = new Font("Segoe UI Semibold", 12F);
            createRoomButton.ForeColor = Color.SteelBlue;
            createRoomButton.Location = new Point(20, 10);
            createRoomButton.Margin = new Padding(20, 10, 20, 10);
            createRoomButton.Name = "createRoomButton";
            createRoomButton.Size = new Size(278, 89);
            createRoomButton.TabIndex = 18;
            createRoomButton.Text = "Create room";
            createRoomButton.UseVisualStyleBackColor = true;
            createRoomButton.Click += createRoomButton_Click_1;
            // 
            // MainMenuPage
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(800, 450);
            Controls.Add(menuTableLayoutPanel);
            Controls.Add(titleLabel);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainMenuPage";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Trivia - Main Menu";
            menuTableLayoutPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label titleLabel;
        private Button personalStatsButton;
        private Button logoutButton;
        private TableLayoutPanel menuTableLayoutPanel;
        private Button createRoomButton;
        private Button highScoresButton;
        private Button joinRoomButton;
    }
}