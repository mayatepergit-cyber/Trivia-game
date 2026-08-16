using System;
using System.Text;
using System.Text.Json;

namespace client
{
    class Serialization
    {
        //codes for each request type
        const int LOGIN_CODE = 1;
        const int SIGN_UP_CODE = 2;
        const int LOGOUT_CODE = 3;
        const int GET_ROOMS_CODE = 4;
        const int GET_PLAYERS_IN_ROOM_CODE = 5;
        const int JOIN_ROOM_CODE = 6;
        const int CREATE_ROOM_CODE = 7;
        const int HIGH_SCORE_CODE = 8;
        const int PERSONAL_STATS_CODE = 9;
        const int CLOSE_ROOM_CODE = 10;
        const int START_GAME_CODE = 11;
        const int GET_ROOM_STATE_CODE = 12;
        const int LEAVE_ROOM_CODE = 13;
        const int LEAVE_GAME_CODE = 14;
        const int SUBMIT_ANSWER_CODE = 15;
        const int GET_QUESTION_CODE = 16;
        const int GET_GAME_RESULTS_CODE = 17;

        public byte[] SerializeLoginRequest(string username, string password)
        {
            var loginData = new
            {
                username = username,
                password = password
            };

            string json = JsonSerializer.Serialize(loginData);
            return BuildPacket(LOGIN_CODE, json);

        }

        public byte[] SerializeSignupRequest(string username, string password, string email)
        {
            var signupData = new
            {
                username = username,
                password = password,
                email = email
            };

            string json = JsonSerializer.Serialize(signupData);
            return BuildPacket(SIGN_UP_CODE, json);

        }

        public byte[] SerializeLogoutRequest()
        {
            string json = "{}";
            return BuildPacket(LOGOUT_CODE, json);

        }

        public byte[] SerializeGetRoomsRequest()
        {
            string json = "{}";
            return BuildPacket(GET_ROOMS_CODE, json);

        }

        public byte[] SerializeGetPlayersInRoomRequest(uint roomId)
        {
            var requestData = new
            {
                roomId = roomId
            };

            string json = JsonSerializer.Serialize(requestData);
            return BuildPacket(GET_PLAYERS_IN_ROOM_CODE, json);

        }

        public byte[] SerializeJoinRoomRequest(uint roomId)
        {
            var requestData = new
            {
                roomId = roomId
            };

            string json = JsonSerializer.Serialize(requestData);
            return BuildPacket(JOIN_ROOM_CODE, json);

        }

        public byte[] SerializeCreateRoomRequest(string roomName, uint maxUsers, uint questionCount, uint answerTimeout)
        {
            var requestData = new
            {
                roomName = roomName,
                maxUsers = maxUsers,
                questionCount = questionCount,
                answerTimeout = answerTimeout
            };

            string json = JsonSerializer.Serialize(requestData);
            return BuildPacket(CREATE_ROOM_CODE, json);

        }

        public byte[] SerializeHighScoreRequest()
        {
            string json = "{}";
            return BuildPacket(HIGH_SCORE_CODE, json);

        }

        public byte[] SerializePersonalStatsRequest()
        {
            string json = "{}";
            return BuildPacket(PERSONAL_STATS_CODE, json);

        }

        public byte[] SerializeCloseRoomRequest()
        {
            string json = "{}";
            return BuildPacket(CLOSE_ROOM_CODE, json);

        }

        public byte[] SerializeStartGameRequest()
        {
            string json = "{}";
            return BuildPacket(START_GAME_CODE, json);

        }

        public byte[] SerializeGetRoomStateRequest()
        {
            string json = "{}";
            return BuildPacket(GET_ROOM_STATE_CODE, json);

        }

        public byte[] SerializeLeaveRoomRequest()
        {
            string json = "{}";
            return BuildPacket(LEAVE_ROOM_CODE, json);

        }

        public byte[] SerializeLeaveGameRequest()
        {
            string json = "{}";
            return BuildPacket(LEAVE_GAME_CODE, json);

        }

        public byte[] SerializeSubmitAnswerRequest(uint answerId, uint answerTime)
        {
            var requestData = new
            {
                answerId = answerId,
                answerTime = answerTime
            };

            string json = JsonSerializer.Serialize(requestData);
            return BuildPacket(SUBMIT_ANSWER_CODE, json);

        }

        public byte[] SerializeGetQuestionRequest()
        {
            string json = "{}";
            return BuildPacket(GET_QUESTION_CODE, json);

        }

        public byte[] SerializeGetGameResultsRequest()
        {
            string json = "{}";
            return BuildPacket(GET_GAME_RESULTS_CODE, json);

        }

        //build the packet to send
        private byte[] BuildPacket(int code, string json)
        {
            byte[] jsonData = Encoding.UTF8.GetBytes(json);
            byte[] packet = new byte[1 + 4 + jsonData.Length];

            packet[0] = (byte)code;

            byte[] lenBytes = IntToBytes(jsonData.Length);
            Array.Copy(lenBytes, 0, packet, 1, 4);

            Array.Copy(jsonData, 0, packet, 5, jsonData.Length);

            return packet;

        }

        //convert a number to 4 bytes
        private byte[] IntToBytes(int n)
        {
            byte[] bytes = BitConverter.GetBytes(n);

            if (BitConverter.IsLittleEndian)
            {
                Array.Reverse(bytes);

            }

            return bytes;

        }
    }
}
