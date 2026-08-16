using System;
using System.Drawing;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace client
{
    public class RoomWaitingPage : Form
    {
        private Communicator _communicator;
        private Serialization _serializer;
        private System.Windows.Forms.Timer _roomStatusTimer;
        private bool _isAdmin;

        private bool _gotValidRoomState = false;
        private bool _roomClosedHandled = false;
        private bool _gamePageOpened = false;

        private uint _gameQuestionsCount = 0;
        private uint _gameAnswerTime = 0;

        private Label titleLabel;
        private Label statusLabel;
        private Label membersTitleLabel;
        private ListBox membersListBox;
        private Button startGameButton;
        private Button closeRoomButton;
        private Button leaveRoomButton;

        public RoomWaitingPage(Communicator communicator, bool isAdmin)
        {
            _communicator = communicator;
            _serializer = new Serialization();
            _isAdmin = isAdmin;

            BuildDesign();

            //set up timer to check room state
            _roomStatusTimer = new System.Windows.Forms.Timer();
            _roomStatusTimer.Interval = 3000;
            _roomStatusTimer.Tick += roomStatusTimer_Tick;
            _roomStatusTimer.Start();

            RefreshRoomState(false);

        }

        private void BuildDesign()
        {
            this.Text = "Trivia - Waiting Room";
            this.Size = new Size(800, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.AliceBlue;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            titleLabel = new Label();
            titleLabel.Text = _isAdmin ? "WAITING ROOM - ADMIN" : "WAITING ROOM";
            titleLabel.Font = new Font("Perpetua Titling MT", 20, FontStyle.Bold);
            titleLabel.ForeColor = Color.SteelBlue;
            titleLabel.TextAlign = ContentAlignment.MiddleCenter;
            titleLabel.Location = new Point(0, 25);
            titleLabel.Size = new Size(800, 45);
            this.Controls.Add(titleLabel);

            statusLabel = new Label();
            statusLabel.Text = "Loading room status...";
            statusLabel.Font = new Font("Segoe UI", 12, FontStyle.Regular);
            statusLabel.ForeColor = Color.MidnightBlue;
            statusLabel.TextAlign = ContentAlignment.MiddleCenter;
            statusLabel.Location = new Point(100, 85);
            statusLabel.Size = new Size(600, 40);
            this.Controls.Add(statusLabel);

            membersTitleLabel = new Label();
            membersTitleLabel.Text = "Room members:";
            membersTitleLabel.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            membersTitleLabel.ForeColor = Color.MidnightBlue;
            membersTitleLabel.TextAlign = ContentAlignment.MiddleCenter;
            membersTitleLabel.Location = new Point(250, 135);
            membersTitleLabel.Size = new Size(300, 30);
            this.Controls.Add(membersTitleLabel);

            membersListBox = new ListBox();
            membersListBox.Font = new Font("Segoe UI", 12, FontStyle.Regular);
            membersListBox.ForeColor = Color.SteelBlue;
            membersListBox.BackColor = Color.Azure;
            membersListBox.ItemHeight = 25;
            membersListBox.Location = new Point(220, 170);
            membersListBox.Size = new Size(360, 130);
            this.Controls.Add(membersListBox);

            startGameButton = CreateButton("Start Game", 250, 350);
            startGameButton.Click += startGameButton_Click;
            this.Controls.Add(startGameButton);

            closeRoomButton = CreateButton("Close", 420, 350);
            closeRoomButton.Click += closeRoomButton_Click;
            this.Controls.Add(closeRoomButton);

            leaveRoomButton = CreateButton("Leave", 335, 350);
            leaveRoomButton.Click += leaveRoomButton_Click;
            this.Controls.Add(leaveRoomButton);

            //admin sees start and close, members see leave
            startGameButton.Visible = _isAdmin;
            closeRoomButton.Visible = _isAdmin;
            leaveRoomButton.Visible = !_isAdmin;

        }

        private Button CreateButton(string text, int x, int y)
        {
            Button button = new Button();

            button.Text = text;
            button.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            button.ForeColor = Color.SteelBlue;
            button.FlatStyle = FlatStyle.Flat;
            button.Location = new Point(x, y);
            button.Size = new Size(130, 40);

            return button;

        }

        private void roomStatusTimer_Tick(object sender, EventArgs e)
        {
            RefreshRoomState(false);

        }

        private void RefreshRoomState(bool showServerResponse)
        {
            try
            {
                //ask server for room state
                byte[] request = _serializer.SerializeGetRoomStateRequest();
                byte[] responseBytes = _communicator.SendAndReceive(request);
                string json = GetJsonFromResponse(responseBytes);

                UpdateRoomStateOnScreen(json);

            }
            catch (Exception ex)
            {
                if (showServerResponse)
                {
                    MessageBox.Show("Refresh room state failed: " + ex.Message);

                }

            }

        }

        private void UpdateRoomStateOnScreen(string json)
        {
            try
            {
                using (JsonDocument doc = JsonDocument.Parse(json))
                {
                    JsonElement root = doc.RootElement;

                    if (root.TryGetProperty("message", out JsonElement messageElement))
                    {
                        string? message = messageElement.GetString();
                        statusLabel.Text = message ?? "Server returned an error.";
                        HandleClosedRoomIfNeeded();
                        return;

                    }

                    uint status = GetUIntValue(root, "status");

                    //try a few names for question count
                    uint questions = GetUIntValue(root, "questionNum");
                    if (questions == 0)
                    {
                        questions = GetUIntValue(root, "numOfQuestionsInGame");

                    }
                    if (questions == 0)
                    {
                        questions = GetUIntValue(root, "questionCount");

                    }

                    //try a few names for answer time
                    uint time = GetUIntValue(root, "answerTime");
                    if (time == 0)
                    {
                        time = GetUIntValue(root, "timePerQuestion");

                    }
                    if (time == 0)
                    {
                        time = GetUIntValue(root, "answerTimeout");

                    }

                    _gameQuestionsCount = questions;
                    _gameAnswerTime = time;

                    bool gameStarted = IsGameStarted(root);
                    int playersCount = GetPlayersCount(root);

                    //check if the room was closed
                    bool roomStateLooksEmpty =
                        status == 0 &&
                        questions == 0 &&
                        time == 0 &&
                        playersCount == 0;

                    if (!_isAdmin && _gotValidRoomState && roomStateLooksEmpty && !_roomClosedHandled)
                    {
                        _roomClosedHandled = true;

                        if (_roomStatusTimer != null)
                        {
                            _roomStatusTimer.Stop();

                        }

                        MessageBox.Show("The room was closed by the admin.", "Room Closed");
                        this.Close();
                        return;

                    }

                    if (!roomStateLooksEmpty)
                    {
                        _gotValidRoomState = true;

                    }

                    string gameStateText = gameStarted ? "Started" : "Waiting";

                    statusLabel.Text =
                        "Game: " + gameStateText +
                        " | Questions: " + questions +
                        " | Time: " + time + " sec";

                    UpdateMembersList(root);

                    if (gameStarted)
                    {
                        OpenGamePage();

                    }

                }

            }
            catch
            {
                statusLabel.Text = "Could not read room state.";

            }

        }

        private bool IsGameStarted(JsonElement root)
        {
            if (root.TryGetProperty("gameStarted", out JsonElement gameStartedElement))
            {
                return GetBoolValue(gameStartedElement);

            }

            if (root.TryGetProperty("hasGameBegun", out JsonElement hasGameBegunElement))
            {
                return GetBoolValue(hasGameBegunElement);

            }

            if (root.TryGetProperty("gameStatus", out JsonElement gameStatusElement))
            {
                return GetBoolValue(gameStatusElement);

            }

            if (root.TryGetProperty("roomStatus", out JsonElement roomStatusElement))
            {
                return GetBoolValue(roomStatusElement);

            }

            return false;

        }

        private bool GetBoolValue(JsonElement element)
        {
            if (element.ValueKind == JsonValueKind.True)
            {
                return true;

            }

            if (element.ValueKind == JsonValueKind.False)
            {
                return false;

            }

            if (element.ValueKind == JsonValueKind.Number)
            {
                return element.GetUInt32() != 0;

            }

            if (element.ValueKind == JsonValueKind.String)
            {
                string? value = element.GetString();

                if (value == "Started" || value == "started" || value == "true" || value == "1")
                {
                    return true;

                }

            }

            return false;

        }

        private void OpenGamePage()
        {
            if (_gamePageOpened)
            {
                return;

            }

            _gamePageOpened = true;

            if (_roomStatusTimer != null)
            {
                _roomStatusTimer.Stop();

            }

            GamePage gamePage = new GamePage(_communicator, _isAdmin, _gameQuestionsCount, _gameAnswerTime);

            gamePage.FormClosed += (s, e) =>
            {
                this.Close();

            };

            gamePage.Show();
            this.Hide();

        }

        private void HandleClosedRoomIfNeeded()
        {
            if (!_isAdmin && _gotValidRoomState && !_roomClosedHandled)
            {
                _roomClosedHandled = true;

                if (_roomStatusTimer != null)
                {
                    _roomStatusTimer.Stop();

                }

                MessageBox.Show("The room was closed by the admin.", "Room Closed");
                this.Close();

            }

        }

        private void UpdateMembersList(JsonElement root)
        {
            membersListBox.Items.Clear();

            if (root.TryGetProperty("players", out JsonElement playersElement))
            {
                AddUsersFromJsonArray(playersElement);
                return;

            }

            if (root.TryGetProperty("users", out JsonElement usersElement))
            {
                AddUsersFromJsonArray(usersElement);
                return;

            }

        }

        private int GetPlayersCount(JsonElement root)
        {
            if (root.TryGetProperty("players", out JsonElement playersElement))
            {
                return playersElement.GetArrayLength();

            }

            if (root.TryGetProperty("users", out JsonElement usersElement))
            {
                return usersElement.GetArrayLength();

            }

            return 0;

        }

        private void AddUsersFromJsonArray(JsonElement arrayElement)
        {
            foreach (JsonElement item in arrayElement.EnumerateArray())
            {
                string? name = item.GetString();

                if (!string.IsNullOrEmpty(name))
                {
                    membersListBox.Items.Add(name);

                }

            }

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

        private void startGameButton_Click(object sender, EventArgs e)
        {
            SendRoomAction(
                _serializer.SerializeStartGameRequest(),
                "Start Game - Server Response"
            );

            OpenGamePage();

        }

        private void closeRoomButton_Click(object sender, EventArgs e)
        {
            SendRoomAction(
                _serializer.SerializeCloseRoomRequest(),
                "Close Room - Server Response"
            );

            StopTimerAndClose();

        }

        private void leaveRoomButton_Click(object sender, EventArgs e)
        {
            SendRoomAction(
                _serializer.SerializeLeaveRoomRequest(),
                "Leave Room - Server Response"
            );

            StopTimerAndClose();

        }

        private void SendRoomAction(byte[] request, string title)
        {
            try
            {
                byte[] responseBytes = _communicator.SendAndReceive(request);
                string json = GetJsonFromResponse(responseBytes);

            }
            catch (Exception ex)
            {
                MessageBox.Show(title + " failed: " + ex.Message);

            }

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

        private void StopTimerAndClose()
        {
            if (_roomStatusTimer != null)
            {
                _roomStatusTimer.Stop();

            }

            this.Close();

        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_roomStatusTimer != null)
            {
                _roomStatusTimer.Stop();

            }

            base.OnFormClosing(e);

        }
    }
}
