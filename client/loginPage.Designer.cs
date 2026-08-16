namespace client
{
    partial class loginPage
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            userNameLabel = new Label();
            passwordLabel = new Label();
            userNameText = new TextBox();
            passwordText = new TextBox();
            titleLabel = new Label();
            backButton = new Button();
            loginButton = new Button();
            SuspendLayout();
            // 
            // userNameLabel
            // 
            userNameLabel.AutoSize = true;
            userNameLabel.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            userNameLabel.ForeColor = Color.MidnightBlue;
            userNameLabel.Location = new Point(247, 170);
            userNameLabel.Margin = new Padding(4, 0, 4, 0);
            userNameLabel.Name = "userNameLabel";
            userNameLabel.Size = new Size(126, 32);
            userNameLabel.TabIndex = 1;
            userNameLabel.Text = "Username:";
            // 
            // passwordLabel
            // 
            passwordLabel.AutoSize = true;
            passwordLabel.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            passwordLabel.ForeColor = Color.MidnightBlue;
            passwordLabel.Location = new Point(247, 233);
            passwordLabel.Margin = new Padding(4, 0, 4, 0);
            passwordLabel.Name = "passwordLabel";
            passwordLabel.Size = new Size(116, 32);
            passwordLabel.TabIndex = 3;
            passwordLabel.Text = "Password:";
            // 
            // userNameText
            // 
            userNameText.Location = new Point(422, 170);
            userNameText.Margin = new Padding(4);
            userNameText.Name = "userNameText";
            userNameText.Size = new Size(236, 31);
            userNameText.TabIndex = 2;
            // 
            // passwordText
            // 
            passwordText.Location = new Point(422, 233);
            passwordText.Margin = new Padding(4);
            passwordText.Name = "passwordText";
            passwordText.Size = new Size(236, 31);
            passwordText.TabIndex = 4;
            passwordText.UseSystemPasswordChar = true;
            // 
            // titleLabel
            // 
            titleLabel.Dock = DockStyle.Top;
            titleLabel.Font = new Font("Perpetua Titling MT", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            titleLabel.ForeColor = Color.SteelBlue;
            titleLabel.Location = new Point(0, 0);
            titleLabel.Margin = new Padding(4, 0, 4, 0);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(875, 112);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "LOGIN";
            titleLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // backButton
            // 
            backButton.FlatAppearance.BorderColor = Color.SteelBlue;
            backButton.FlatAppearance.BorderSize = 2;
            backButton.FlatStyle = FlatStyle.Flat;
            backButton.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            backButton.ForeColor = Color.SteelBlue;
            backButton.Location = new Point(450, 366);
            backButton.Name = "backButton";
            backButton.Size = new Size(121, 46);
            backButton.TabIndex = 16;
            backButton.Text = "Back";
            backButton.UseVisualStyleBackColor = true;
            backButton.Click += backButton_Click;
            // 
            // loginButton
            // 
            loginButton.FlatAppearance.BorderColor = Color.SteelBlue;
            loginButton.FlatAppearance.BorderSize = 2;
            loginButton.FlatStyle = FlatStyle.Flat;
            loginButton.Font = new Font("Segoe UI Semibold", 9F);
            loginButton.ForeColor = Color.SteelBlue;
            loginButton.Location = new Point(310, 365);
            loginButton.Name = "loginButton";
            loginButton.Size = new Size(121, 47);
            loginButton.TabIndex = 15;
            loginButton.Text = "Login";
            loginButton.UseVisualStyleBackColor = true;
            loginButton.Click += loginButton_Click;
            // 
            // loginPage
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(875, 562);
            Controls.Add(backButton);
            Controls.Add(loginButton);
            Controls.Add(passwordText);
            Controls.Add(passwordLabel);
            Controls.Add(userNameText);
            Controls.Add(userNameLabel);
            Controls.Add(titleLabel);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "loginPage";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Trivia - Login";
            Load += loginPage_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label userNameLabel;
        private Label passwordLabel;
        private TextBox userNameText;
        private TextBox passwordText;
        private Label titleLabel;
        private Button backButton;
        private Button loginButton;
    }
}