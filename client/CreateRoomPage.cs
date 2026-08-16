using System;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace client
{
    public partial class CreateRoomPage : Form
    {
        private Communicator _communicator;
        private Serialization _serializer;

        public CreateRoomPage(Communicator communicator)
        {
            InitializeComponent();

            //save communicator and serializer
            _communicator = communicator;
            _serializer = new Serialization();

        }

        private void createButton_Click(object sender, EventArgs e)
        {
            try
            {
                //get the room settings
                string roomName = roomNameTextBox.Text;
                uint maxUsers = uint.Parse(maxPlayersTextBox.Text);
                uint questionCount = uint.Parse(questionCountTextBox.Text);
                uint answerTimeout = uint.Parse(timePerQuestionTextBox.Text);

                //send create room request
                byte[] request = _serializer.SerializeCreateRoomRequest(roomName, maxUsers, questionCount, answerTimeout);
                byte[] responseBytes = _communicator.SendAndReceive(request);

                string json = GetJsonFromResponse(responseBytes);

                using (JsonDocument doc = JsonDocument.Parse(json))
                {
                    if (doc.RootElement.TryGetProperty("status", out JsonElement statusElement))
                    {
                        uint status = statusElement.GetUInt32();

                        if (status == 1)
                        {
                            MessageBox.Show("Room created successfully. You are now the room admin.", "Create Room");

                            //open the waiting room
                            RoomWaitingPage waitingPage = new RoomWaitingPage(_communicator, true);
                            this.Hide();
                            waitingPage.ShowDialog();
                            this.Close();

                        }
                        else
                        {
                            MessageBox.Show("Room creation failed.", "Create Room");

                        }

                    }
                    else
                    {
                        MessageBox.Show("Server response does not contain status.");

                    }

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Create room failed: " + ex.Message);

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

        private void backButton_Click_1(object sender, EventArgs e)
        {
            this.Close();

        }

        private void titleLabel_Click(object sender, EventArgs e)
        {

        }
    }
}
