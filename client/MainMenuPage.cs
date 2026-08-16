using System;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace client
{
    public partial class MainMenuPage : Form
    {
        private Communicator m_communicator;
        private Serialization m_serializer;

        public MainMenuPage(Communicator communicator)
        {
            InitializeComponent();

            //save the communicator and serializer
            m_communicator = communicator;
            m_serializer = new Serialization();

        }

        private void createRoomButton_Click_1(object sender, EventArgs e)
        {
            //open create room page
            CreateRoomPage page = new CreateRoomPage(m_communicator);
            page.ShowDialog();

        }

        private void joinRoomButton_Click(object sender, EventArgs e)
        {
            //open join room page
            JoinRoomPage page = new JoinRoomPage(m_communicator);
            page.ShowDialog();

        }

        private void personalStatsButton_Click(object sender, EventArgs e)
        {
            //open personal stats page
            PersonalStatisticsPage page = new PersonalStatisticsPage(m_communicator);
            page.ShowDialog();

        }

        private void highScoresButton_Click(object sender, EventArgs e)
        {
            //open high scores page
            HighScoresPage page = new HighScoresPage(m_communicator);
            page.ShowDialog();

        }

        private void logoutButton_Click(object sender, EventArgs e)
        {
            try
            {
                //send logout request
                byte[] request = m_serializer.SerializeLogoutRequest();
                byte[] responseBytes = m_communicator.SendAndReceive(request);

                string json = GetJsonFromResponse(responseBytes);

                using (JsonDocument doc = JsonDocument.Parse(json))
                {
                    if (doc.RootElement.TryGetProperty("status", out JsonElement statusElement))
                    {
                        uint status = statusElement.GetUInt32();

                        if (status == 1)
                        {
                            MessageBox.Show("Logged out successfully.", "Logout");
                            this.Close();
                            return;

                        }

                    }

                    MessageBox.Show("Logout failed.", "Logout");

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Logout failed: " + ex.Message, "Logout");

            }

        }

        //get the json from the response
        private string GetJsonFromResponse(byte[] data)
        {
            if (data == null || data.Length <= 5)
            {
                return "{}";

            }

            //skip the first 5 bytes
            return Encoding.UTF8.GetString(data, 5, data.Length - 5);

        }
    }
}
