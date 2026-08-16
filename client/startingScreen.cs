using System;
using System.Windows.Forms;

namespace client
{
    public partial class startingScreen : Form
    {
        private Communicator _communicator;

        public startingScreen(Communicator communicator)
        {
            InitializeComponent();
            _communicator = communicator;

        }

        private void loginButton_Click_1(object sender, EventArgs e)
        {
            //open the login page
            loginPage page = new loginPage(_communicator);
            this.Hide();
            page.ShowDialog();
            this.Show();

        }

        private void signupButton_Click_1(object sender, EventArgs e)
        {
            //open the signup page
            SignupPage page = new SignupPage(_communicator);
            this.Hide();
            page.ShowDialog();
            this.Show();

        }

        private void exitButton_Click_1(object sender, EventArgs e)
        {
            //disconnect and close
            _communicator.Disconnect();
            Application.Exit();

        }
    }
}
