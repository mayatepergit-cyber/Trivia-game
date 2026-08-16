using System;
using System.Windows.Forms;

namespace client
{
    public partial class loginPage : Form
    {
        private Communicator _communicator;
        private Serialization _serializer;
        private Deserialization _deserializer;

        public loginPage(Communicator communicator)
        {
            InitializeComponent();
            _communicator = communicator;
            _serializer = new Serialization();
            _deserializer = new Deserialization();

        }

        private void backButton_Click(object sender, EventArgs e)
        {
            //close this page
            this.Close();

        }

        private void loginButton_Click(object sender, EventArgs e)
        {
            try
            {
                //make the login request
                byte[] request = _serializer.SerializeLoginRequest(userNameText.Text, passwordText.Text);

                //send the request
                byte[] responseBytes = _communicator.SendAndReceive(request);

                //read the response
                LoginResponse response = _deserializer.DeserializeLoginResponse(responseBytes);

                //check if login worked
                if (response.status == 1)
                {
                    MessageBox.Show("Login succeeded", "Server Response");

                    //open the main menu
                    MainMenuPage mainMenu = new MainMenuPage(_communicator);
                    this.Hide();
                    mainMenu.ShowDialog();
                    this.Close();

                }
                else
                {
                    MessageBox.Show("Login failed.", "Server Response");

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Login failed: " + ex.Message);

            }

        }

        private void loginPage_Load(object sender, EventArgs e)
        {

        }
    }
}
