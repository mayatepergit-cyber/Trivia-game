namespace client
{
    partial class SignupPage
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
            backButton = new Button();
            signupButton = new Button();
            passwordText = new TextBox();
            passwordLabel = new Label();
            userNameText = new TextBox();
            userNameLabel = new Label();
            emailText = new TextBox();
            emailLabel = new Label();
            SuspendLayout();
            // 
            // titleLabel
            // 
            titleLabel.Dock = DockStyle.Top;
            titleLabel.Font = new Font("Perpetua Titling MT", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            titleLabel.ForeColor = Color.SteelBlue;
            titleLabel.Location = new Point(0, 0);
            titleLabel.Margin = new Padding(4, 0, 4, 0);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(800, 112);
            titleLabel.TabIndex = 8;
            titleLabel.Text = "SIGN UP";
            titleLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // backButton
            // 
            backButton.FlatAppearance.BorderColor = Color.SteelBlue;
            backButton.FlatAppearance.BorderSize = 2;
            backButton.FlatStyle = FlatStyle.Flat;
            backButton.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            backButton.ForeColor = Color.SteelBlue;
            backButton.Location = new Point(406, 333);
            backButton.Name = "backButton";
            backButton.Size = new Size(121, 46);
            backButton.TabIndex = 22;
            backButton.Text = "Back";
            backButton.UseVisualStyleBackColor = true;
            backButton.Click += backButton_Click;
            // 
            // signupButton
            // 
            signupButton.FlatAppearance.BorderColor = Color.SteelBlue;
            signupButton.FlatAppearance.BorderSize = 2;
            signupButton.FlatStyle = FlatStyle.Flat;
            signupButton.Font = new Font("Segoe UI Semibold", 9F);
            signupButton.ForeColor = Color.SteelBlue;
            signupButton.Location = new Point(266, 332);
            signupButton.Name = "signupButton";
            signupButton.Size = new Size(121, 47);
            signupButton.TabIndex = 21;
            signupButton.Text = "Sign up";
            signupButton.UseVisualStyleBackColor = true;
            signupButton.Click += signupButton_Click;
            // 
            // passwordText
            // 
            passwordText.Location = new Point(370, 167);
            passwordText.Margin = new Padding(4);
            passwordText.Name = "passwordText";
            passwordText.Size = new Size(236, 31);
            passwordText.TabIndex = 20;
            passwordText.UseSystemPasswordChar = true;
            // 
            // passwordLabel
            // 
            passwordLabel.AutoSize = true;
            passwordLabel.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            passwordLabel.ForeColor = Color.MidnightBlue;
            passwordLabel.Location = new Point(195, 167);
            passwordLabel.Margin = new Padding(4, 0, 4, 0);
            passwordLabel.Name = "passwordLabel";
            passwordLabel.Size = new Size(116, 32);
            passwordLabel.TabIndex = 19;
            passwordLabel.Text = "Password:";
            // 
            // userNameText
            // 
            userNameText.Location = new Point(370, 104);
            userNameText.Margin = new Padding(4);
            userNameText.Name = "userNameText";
            userNameText.Size = new Size(236, 31);
            userNameText.TabIndex = 18;
            // 
            // userNameLabel
            // 
            userNameLabel.AutoSize = true;
            userNameLabel.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            userNameLabel.ForeColor = Color.MidnightBlue;
            userNameLabel.Location = new Point(195, 104);
            userNameLabel.Margin = new Padding(4, 0, 4, 0);
            userNameLabel.Name = "userNameLabel";
            userNameLabel.Size = new Size(126, 32);
            userNameLabel.TabIndex = 17;
            userNameLabel.Text = "Username:";
            // 
            // emailText
            // 
            emailText.Location = new Point(370, 236);
            emailText.Margin = new Padding(4);
            emailText.Name = "emailText";
            emailText.Size = new Size(236, 31);
            emailText.TabIndex = 24;
            // 
            // emailLabel
            // 
            emailLabel.AutoSize = true;
            emailLabel.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            emailLabel.ForeColor = Color.MidnightBlue;
            emailLabel.Location = new Point(195, 236);
            emailLabel.Margin = new Padding(4, 0, 4, 0);
            emailLabel.Name = "emailLabel";
            emailLabel.Size = new Size(76, 32);
            emailLabel.TabIndex = 23;
            emailLabel.Text = "Email:";
            // 
            // SignupPage
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(800, 450);
            Controls.Add(emailText);
            Controls.Add(emailLabel);
            Controls.Add(backButton);
            Controls.Add(signupButton);
            Controls.Add(passwordText);
            Controls.Add(passwordLabel);
            Controls.Add(userNameText);
            Controls.Add(userNameLabel);
            Controls.Add(titleLabel);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "SignupPage";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Trivia - Signup";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label titleLabel;
        private Button backButton;
        private Button signupButton;
        private TextBox passwordText;
        private Label passwordLabel;
        private TextBox userNameText;
        private Label userNameLabel;
        private TextBox emailText;
        private Label emailLabel;
    }
}
