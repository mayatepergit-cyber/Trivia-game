using System;
using System.Drawing;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace client
{
    public partial class PersonalStatisticsPage : Form
    {
        private Communicator _communicator;
        private Serialization _serializer;

        public PersonalStatisticsPage(Communicator communicator)
        {
            InitializeComponent();

            //save communicator and serializer
            _communicator = communicator;
            _serializer = new Serialization();

            //center the labels
            gamesLabel.AutoSize = false;
            gamesLabel.Size = new Size(500, 32);
            gamesLabel.Location = new Point((this.ClientSize.Width - gamesLabel.Width) / 2, gamesLabel.Location.Y);
            gamesLabel.TextAlign = ContentAlignment.MiddleCenter;

            correctAnswersLabel.AutoSize = false;
            correctAnswersLabel.Size = new Size(500, 32);
            correctAnswersLabel.Location = new Point((this.ClientSize.Width - correctAnswersLabel.Width) / 2, correctAnswersLabel.Location.Y);
            correctAnswersLabel.TextAlign = ContentAlignment.MiddleCenter;

            totalAnswersLabel.AutoSize = false;
            totalAnswersLabel.Size = new Size(500, 32);
            totalAnswersLabel.Location = new Point((this.ClientSize.Width - totalAnswersLabel.Width) / 2, totalAnswersLabel.Location.Y);
            totalAnswersLabel.TextAlign = ContentAlignment.MiddleCenter;

            averageTimeLabel.AutoSize = false;
            averageTimeLabel.Size = new Size(500, 32);
            averageTimeLabel.Location = new Point((this.ClientSize.Width - averageTimeLabel.Width) / 2, averageTimeLabel.Location.Y);
            averageTimeLabel.TextAlign = ContentAlignment.MiddleCenter;

            //load the stats
            LoadPersonalStatistics();

        }

        private void LoadPersonalStatistics()
        {
            try
            {
                //ask server for stats
                byte[] request = _serializer.SerializePersonalStatsRequest();
                byte[] responseBytes = _communicator.SendAndReceive(request);

                string json = GetJsonFromResponse(responseBytes);

                using (JsonDocument doc = JsonDocument.Parse(json))
                {
                    JsonElement root = doc.RootElement;

                    if (root.TryGetProperty("message", out JsonElement messageElement))
                    {
                        MessageBox.Show(messageElement.GetString(), "Personal Statistics");
                        return;

                    }

                    if (!root.TryGetProperty("statistics", out JsonElement statisticsElement))
                    {
                        MessageBox.Show("Server response does not contain statistics.", "Personal Statistics");
                        return;

                    }

                    //get up to 4 stats
                    string[] statistics = new string[4];
                    int index = 0;

                    foreach (JsonElement item in statisticsElement.EnumerateArray())
                    {
                        if (index < statistics.Length)
                        {
                            statistics[index] = item.GetString() ?? "";
                            index++;

                        }

                    }

                    //set the label text
                    gamesLabel.Text = statistics.Length > 0 && !string.IsNullOrEmpty(statistics[0])
                        ? statistics[0]
                        : "Games: 0";

                    correctAnswersLabel.Text = statistics.Length > 1 && !string.IsNullOrEmpty(statistics[1])
                        ? statistics[1]
                        : "Correct answers: 0";

                    totalAnswersLabel.Text = statistics.Length > 2 && !string.IsNullOrEmpty(statistics[2])
                        ? statistics[2]
                        : "Total answers: 0";

                    averageTimeLabel.Text = statistics.Length > 3 && !string.IsNullOrEmpty(statistics[3])
                        ? statistics[3]
                        : "Average answer time: 0.00";

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load personal statistics: " + ex.Message, "Personal Statistics");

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

        private void backButton_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void titleLabel_Click(object sender, EventArgs e)
        {

        }
    }
}
