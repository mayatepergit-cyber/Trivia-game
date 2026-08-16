using System;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace client
{
    public partial class HighScoresPage : Form
    {
        private Communicator _communicator;
        private Serialization _serializer;

        public HighScoresPage(Communicator communicator)
        {
            InitializeComponent();

            //save communicator and serializer
            _communicator = communicator;
            _serializer = new Serialization();

            //load scores when page opens
            LoadHighScores();

        }

        private void LoadHighScores()
        {
            try
            {
                //ask server for high scores
                byte[] request = _serializer.SerializeHighScoreRequest();
                byte[] responseBytes = _communicator.SendAndReceive(request);

                string json = GetJsonFromResponse(responseBytes);

                using (JsonDocument doc = JsonDocument.Parse(json))
                {
                    JsonElement root = doc.RootElement;

                    if (root.TryGetProperty("message", out JsonElement messageElement))
                    {
                        MessageBox.Show(messageElement.GetString(), "High Scores");
                        return;

                    }

                    if (!root.TryGetProperty("statistics", out JsonElement statisticsElement))
                    {
                        MessageBox.Show("Server response does not contain high scores.", "High Scores");
                        return;

                    }

                    highScoresListBox.Items.Clear();

                    int place = 1;

                    foreach (JsonElement item in statisticsElement.EnumerateArray())
                    {
                        string scoreLine = item.GetString() ?? "";

                        if (!string.IsNullOrEmpty(scoreLine))
                        {
                            highScoresListBox.Items.Add(place + ". " + scoreLine);
                            place++;

                        }

                    }

                    if (highScoresListBox.Items.Count == 0)
                    {
                        highScoresListBox.Items.Add("No high scores yet.");

                    }

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load high scores: " + ex.Message, "High Scores");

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

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void backButton_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void highScoresListBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
