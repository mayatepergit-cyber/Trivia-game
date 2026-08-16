using System;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace client
{
    public class GameResultsPage : Form
    {
        private Communicator _communicator;
        private Serialization _serializer;

        private Label titleLabel = null!;
        private Label winnerLabel = null!;
        private ListView resultsListView = null!;
        private Button closeButton = null!;

        private System.Windows.Forms.Timer _resultsTimer = null!;
        private bool _leaveGameSent = false;

        public GameResultsPage(Communicator communicator)
        {
            _communicator = communicator;
            _serializer = new Serialization();

            BuildDesign();
            BuildTimer();

        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            winnerLabel.Text = "Waiting for all players to finish...";
            resultsListView.Items.Clear();

            //start checking for results
            _resultsTimer.Start();
            LoadResultsFromServer();

        }

        private void BuildDesign()
        {
            this.Text = "Trivia - Game Results";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.AliceBlue;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            titleLabel = new Label();
            titleLabel.Text = "GAME RESULTS";
            titleLabel.Font = new Font("Perpetua Titling MT", 22, FontStyle.Bold);
            titleLabel.ForeColor = Color.SteelBlue;
            titleLabel.TextAlign = ContentAlignment.MiddleCenter;
            titleLabel.AutoSize = false;
            titleLabel.Location = new Point(0, 25);
            titleLabel.Size = new Size(900, 55);
            this.Controls.Add(titleLabel);

            winnerLabel = new Label();
            winnerLabel.Text = "Waiting for all players to finish...";
            winnerLabel.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            winnerLabel.ForeColor = Color.MidnightBlue;
            winnerLabel.TextAlign = ContentAlignment.MiddleCenter;
            winnerLabel.AutoSize = false;
            winnerLabel.Location = new Point(100, 90);
            winnerLabel.Size = new Size(700, 40);
            this.Controls.Add(winnerLabel);

            resultsListView = new ListView();
            resultsListView.View = View.Details;
            resultsListView.FullRowSelect = true;
            resultsListView.GridLines = true;
            resultsListView.Font = new Font("Segoe UI", 11, FontStyle.Regular);
            resultsListView.ForeColor = Color.MidnightBlue;
            resultsListView.BackColor = Color.Azure;
            resultsListView.Location = new Point(120, 155);
            resultsListView.Size = new Size(660, 300);

            resultsListView.Columns.Add("Player", 220);
            resultsListView.Columns.Add("Correct Answers", 200);
            resultsListView.Columns.Add("Average Time", 200);

            this.Controls.Add(resultsListView);

            closeButton = new Button();
            closeButton.Text = "Close";
            closeButton.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            closeButton.ForeColor = Color.SteelBlue;
            closeButton.FlatStyle = FlatStyle.Flat;
            closeButton.Location = new Point(375, 495);
            closeButton.Size = new Size(150, 42);
            closeButton.Click += closeButton_Click;
            this.Controls.Add(closeButton);

        }

        private void BuildTimer()
        {
            //check every second for results
            _resultsTimer = new System.Windows.Forms.Timer();
            _resultsTimer.Interval = 1000;
            _resultsTimer.Tick += resultsTimer_Tick;

        }

        private void resultsTimer_Tick(object? sender, EventArgs e)
        {
            LoadResultsFromServer();

        }

        private void LoadResultsFromServer()
        {
            try
            {
                byte[] request = _serializer.SerializeGetGameResultsRequest();
                byte[] responseBytes = _communicator.SendAndReceive(request);
                string json = GetJsonFromResponse(responseBytes);

                ShowResults(json);

            }
            catch
            {
                winnerLabel.Text = "Waiting for all players to finish...";

            }

        }

        private void ShowResults(string json)
        {
            try
            {
                using (JsonDocument doc = JsonDocument.Parse(json))
                {
                    JsonElement root = doc.RootElement;

                    if (root.TryGetProperty("message", out JsonElement messageElement))
                    {
                        string message = messageElement.GetString() ?? "";

                        if (message == "Game is not finished yet")
                        {
                            winnerLabel.Text = "Waiting for all players to finish...";
                            return;

                        }

                        winnerLabel.Text = "Waiting for all players to finish...";
                        return;

                    }

                    if (!root.TryGetProperty("results", out JsonElement resultsElement))
                    {
                        winnerLabel.Text = "Waiting for all players to finish...";
                        return;

                    }

                    //results are ready stop the timer
                    _resultsTimer.Stop();
                    resultsListView.Items.Clear();

                    string winnerName = "";
                    uint bestScore = 0;
                    bool hasWinner = false;
                    bool isTie = false;

                    foreach (JsonElement playerElement in resultsElement.EnumerateArray())
                    {
                        //try a few names for username
                        string username = GetStringValue(playerElement, "Username");
                        if (username == "")
                        {
                            username = GetStringValue(playerElement, "username");

                        }

                        //try a few names for correct answers
                        uint correctAnswers = GetUIntValue(playerElement, "CorrectAnswersCount");
                        if (correctAnswers == 0)
                        {
                            correctAnswers = GetUIntValue(playerElement, "correctAnswerCount");

                        }
                        if (correctAnswers == 0)
                        {
                            correctAnswers = GetUIntValue(playerElement, "correctAnswers");

                        }

                        //try a few names for average time
                        double averageTime = GetDoubleValue(playerElement, "averageAnswerTime");
                        if (averageTime == 0)
                        {
                            averageTime = GetDoubleValue(playerElement, "AverageAnswerTime");

                        }

                        ListViewItem item = new ListViewItem(username);
                        item.SubItems.Add(correctAnswers.ToString());
                        item.SubItems.Add(averageTime.ToString("0.0", CultureInfo.InvariantCulture) + " sec");

                        resultsListView.Items.Add(item);

                        //track the winner
                        if (!hasWinner)
                        {
                            winnerName = username;
                            bestScore = correctAnswers;
                            hasWinner = true;
                            isTie = false;

                        }
                        else if (correctAnswers > bestScore)
                        {
                            winnerName = username;
                            bestScore = correctAnswers;
                            isTie = false;

                        }
                        else if (correctAnswers == bestScore)
                        {
                            isTie = true;

                        }

                    }

                    if (!hasWinner)
                    {
                        winnerLabel.Text = "Winner: Not available";

                    }
                    else if (isTie)
                    {
                        winnerLabel.Text = "Winner: Tie with " + bestScore + " correct answers";

                    }
                    else
                    {
                        winnerLabel.Text = "Winner: " + winnerName + " with " + bestScore + " correct answers";

                    }

                }

            }
            catch
            {
                winnerLabel.Text = "Waiting for all players to finish...";

            }

        }

        private string GetStringValue(JsonElement root, string propertyName)
        {
            if (root.TryGetProperty(propertyName, out JsonElement element))
            {
                if (element.ValueKind == JsonValueKind.String)
                {
                    return element.GetString() ?? "";

                }

            }

            return "";

        }

        private uint GetUIntValue(JsonElement root, string propertyName)
        {
            if (root.TryGetProperty(propertyName, out JsonElement element))
            {
                if (element.ValueKind == JsonValueKind.Number)
                {
                    return element.GetUInt32();

                }

            }

            return 0;

        }

        private double GetDoubleValue(JsonElement root, string propertyName)
        {
            if (root.TryGetProperty(propertyName, out JsonElement element))
            {
                if (element.ValueKind == JsonValueKind.Number)
                {
                    return element.GetDouble();

                }

            }

            return 0;

        }

        //get the json from the response
        private string GetJsonFromResponse(byte[] data)
        {
            if (data == null || data.Length <= 5)
            {
                return "{}";

            }

            return Encoding.UTF8.GetString(data, 5, data.Length - 5);

        }

        private void closeButton_Click(object? sender, EventArgs e)
        {
            LeaveGameFromServer();
            this.Close();

        }

        private void LeaveGameFromServer()
        {
            if (_leaveGameSent)
            {
                return;

            }

            _leaveGameSent = true;

            try
            {
                byte[] request = _serializer.SerializeLeaveGameRequest();
                byte[] responseBytes = _communicator.SendAndReceive(request);

            }
            catch
            {

            }

        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_resultsTimer != null)
            {
                _resultsTimer.Stop();

            }

            LeaveGameFromServer();

            base.OnFormClosing(e);

        }
    }
}
