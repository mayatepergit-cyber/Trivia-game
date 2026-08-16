using System;
using System.Windows.Forms;

namespace client
{
    public partial class SignupPage : Form
    {
        private Communicator _communicator;
        private Serialization _serializer;
        private Deserialization _deserializer;

        public SignupPage(Communicator communicator)
        {
            InitializeComponent();
            _communicator = communicator;
            _serializer = new Serialization();
            _deserializer = new Deserialization();

        }

        private void signupButton_Click(object sender, EventArgs e)
        {
            try
            {
                //make the signup request
                byte[] request = _serializer.SerializeSignupRequest(userNameText.Text, passwordText.Text, emailText.Text);

                //send the request
                byte[] responseBytes = _communicator.SendAndReceive(request);

                //read the response
                SignupResponse response = _deserializer.DeserializeSignupResponse(responseBytes);

                if (response.status == 1)
                {
                    MessageBox.Show("Signup succeeded", "Server Response");

                    //open the main menu
                    MainMenuPage mainMenu = new MainMenuPage(_communicator);
                    this.Hide();
                    mainMenu.ShowDialog();
                    this.Close();

                }
                else
                {
                    //signup failed maybe the username is taken
                    MessageBox.Show("Signup failed. User may already exist.", "Server Response");

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Signup failed: " + ex.Message);

            }

        }

        private void backButton_Click(object sender, EventArgs e)
        {
            //go back
            this.Close();

        }
    }
}
