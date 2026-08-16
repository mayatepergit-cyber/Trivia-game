using System;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace client
{
    public partial class JoinRoomPage : Form
    {
        private Communicator _communicator;
        private Serialization _serializer;
        private System.Windows.Forms.Timer _roomsRefreshTimer;

        public JoinRoomPage(Communicator communicator)
        {
            InitializeComponent();

            //save communicator and serializer
            _communicator = communicator;
            _serializer = new Serialization();

            //set up timer to refresh the rooms
            _roomsRefreshTimer = new System.Windows.Forms.Timer();
            _roomsRefreshTimer.Interval = 3000;
            _roomsRefreshTimer.Tick += roomsRefreshTimer_Tick;
            _roomsRefreshTimer.Start();

            //load the rooms
            RefreshRoomsFromServer(false);

        }

        private void roomsRefreshTimer_Tick(object sender, EventArgs e)
        {
            //refresh without showing messages
            RefreshRoomsFromServer(false);

        }

        private void RefreshRoomsFromServer(bool showMessages)
        {
            try
            {
                //ask server for rooms
                byte[] request = _serializer.SerializeGetRoomsRequest();
                byte[] responseBytes = _communicator.SendAndReceive(request);

                string json = GetJsonFromResponse(responseBytes);

                roomsListBox.Items.Clear();

                using (JsonDocument doc = JsonDocument.Parse(json))
                {
                    if (!doc.RootElement.TryGetProperty("rooms", out JsonElement roomsElement))
                    {
                        if (showMessages)
                        {
                            MessageBox.Show("Could not load rooms from server.");

                        }

                        return;

                    }

                    //add rooms to the list
                    foreach (JsonElement roomElement in roomsElement.EnumerateArray())
                    {
                        uint id = roomElement.GetProperty("id").GetUInt32();
                        string? name = roomElement.GetProperty("name").GetString();
                        uint maxPlayers = roomElement.GetProperty("maxPlayers").GetUInt32();
                        uint questions = roomElement.GetProperty("numOfQuestionsInGame").GetUInt32();
                        uint time = roomElement.GetProperty("timePerQuestion").GetUInt32();

                        RoomListItem item = new RoomListItem(id, name, maxPlayers, questions, time);
                        roomsListBox.Items.Add(item);

                    }

                }

                if (roomsListBox.Items.Count == 0 && showMessages)
                {
                    MessageBox.Show("No rooms are currently available.");

                }

            }
            catch (Exception ex)
            {
                //only show error if manual refresh
                if (showMessages)
                {
                    MessageBox.Show("Refresh rooms failed: " + ex.Message);

                }

            }

        }

        private void joinButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (roomsListBox.SelectedItem == null)
                {
                    MessageBox.Show("Please choose a room first.", "Join Room");
                    return;

                }

                RoomListItem selectedRoom = (RoomListItem)roomsListBox.SelectedItem;

                //send join room request
                byte[] request = _serializer.SerializeJoinRoomRequest(selectedRoom.Id);
                byte[] responseBytes = _communicator.SendAndReceive(request);

                string json = GetJsonFromResponse(responseBytes);

                using (JsonDocument doc = JsonDocument.Parse(json))
                {
                    JsonElement root = doc.RootElement;

                    if (root.TryGetProperty("message", out JsonElement messageElement))
                    {
                        string message = messageElement.GetString() ?? "Join room failed.";

                        if (message == "This room is already full")
                        {
                            MessageBox.Show("This room is already full.", "Join Room");

                        }
                        else if (message == "Room was not found")
                        {
                            MessageBox.Show("Room was not found.", "Join Room");

                        }
                        else
                        {
                            MessageBox.Show(message, "Join Room");

                        }

                        RefreshRoomsFromServer(false);
                        return;

                    }

                    if (root.TryGetProperty("status", out JsonElement statusElement))
                    {
                        uint status = statusElement.GetUInt32();

                        if (status == 1)
                        {
                            MessageBox.Show("Joined room successfully.", "Join Room");

                            //stop timer and open waiting room
                            _roomsRefreshTimer.Stop();

                            RoomWaitingPage waitingPage = new RoomWaitingPage(_communicator, false);
                            this.Hide();
                            waitingPage.ShowDialog();
                            this.Close();

                            return;

                        }

                    }

                    MessageBox.Show("Could not join room.", "Join Room");
                    RefreshRoomsFromServer(false);

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Join room failed: " + ex.Message, "Join Room");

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
            //stop the timer before closing
            _roomsRefreshTimer.Stop();

            this.Close();

        }

        private void titleLabel_Click(object sender, EventArgs e)
        {

        }

        //helper class for rooms in the list
        private class RoomListItem
        {
            public uint Id { get; set; }
            public string Name { get; set; }
            public uint MaxPlayers { get; set; }
            public uint Questions { get; set; }
            public uint TimePerQuestion { get; set; }

            public RoomListItem(uint id, string? name, uint maxPlayers, uint questions, uint timePerQuestion)
            {
                Id = id;
                Name = name ?? "Unnamed";
                MaxPlayers = maxPlayers;
                Questions = questions;
                TimePerQuestion = timePerQuestion;

            }

            public override string ToString()
            {
                return Name + " | " +
                       MaxPlayers + " players max, " +
                       Questions + " questions, " +
                       TimePerQuestion + " sec per question";

            }
        }
    }
}
