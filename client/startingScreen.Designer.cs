namespace client
{
    partial class startingScreen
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
            titleLabel = new Label();
            loginButton = new Button();
            signupButton = new Button();
            exitButton = new Button();
            SuspendLayout();
            // 
            // titleLabel
            // 
            titleLabel.Anchor = AnchorStyles.Top;
            titleLabel.Font = new Font("Perpetua Titling MT", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            titleLabel.ForeColor = Color.SteelBlue;
            titleLabel.Location = new Point(0, 4);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(800, 65);
            titleLabel.TabIndex = 4;
            titleLabel.Text = "TRIVIA GAME";
            titleLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // loginButton
            // 
            loginButton.FlatAppearance.BorderColor = Color.SteelBlue;
            loginButton.FlatAppearance.BorderSize = 2;
            loginButton.FlatStyle = FlatStyle.Flat;
            loginButton.Font = new Font("Segoe UI Semibold", 9F);
            loginButton.ForeColor = Color.SteelBlue;
            loginButton.Location = new Point(338, 150);
            loginButton.Name = "loginButton";
            loginButton.Size = new Size(125, 51);
            loginButton.TabIndex = 14;
            loginButton.Text = "Login";
            loginButton.UseVisualStyleBackColor = true;
            loginButton.Click += this.loginButton_Click_1;
            // 
            // signupButton
            // 
            signupButton.FlatAppearance.BorderColor = Color.SteelBlue;
            signupButton.FlatAppearance.BorderSize = 2;
            signupButton.FlatStyle = FlatStyle.Flat;
            signupButton.Font = new Font("Segoe UI Semibold", 9F);
            signupButton.ForeColor = Color.SteelBlue;
            signupButton.Location = new Point(338, 224);
            signupButton.Name = "signupButton";
            signupButton.Size = new Size(125, 51);
            signupButton.TabIndex = 15;
            signupButton.Text = "Sign up";
            signupButton.UseVisualStyleBackColor = true;
            signupButton.Click += signupButton_Click_1;
            // 
            // exitButton
            // 
            exitButton.FlatAppearance.BorderColor = Color.SteelBlue;
            exitButton.FlatAppearance.BorderSize = 2;
            exitButton.FlatStyle = FlatStyle.Flat;
            exitButton.Font = new Font("Segoe UI Semibold", 9F);
            exitButton.ForeColor = Color.SteelBlue;
            exitButton.Location = new Point(338, 301);
            exitButton.Name = "exitButton";
            exitButton.Size = new Size(125, 51);
            exitButton.TabIndex = 16;
            exitButton.Text = "Exit";
            exitButton.UseVisualStyleBackColor = true;
            exitButton.Click += exitButton_Click_1;
            // 
            // startingScreen
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(800, 450);
            Controls.Add(exitButton);
            Controls.Add(signupButton);
            Controls.Add(loginButton);
            Controls.Add(titleLabel);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4, 4, 4, 4);
            MaximizeBox = false;
            Name = "startingScreen";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Trivia Game";
            ResumeLayout(false);
        }

        #endregion

        private Button loginButton;
        private Button signupButton;
        private Button exitButton;
        private Label titleLabel;
    }
}
