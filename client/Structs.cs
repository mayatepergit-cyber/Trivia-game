using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace client
{
    //structs for the requests

    public struct LoginRequest
    {
        public string username;
        public string password;
    }

    public struct SignupRequest
    {
        public string username;
        public string password;
        public string email;
    }

    public struct GetPlayersInRoomRequest
    {
        public uint roomId;
    }

    public struct JoinRoomRequest
    {
        public uint roomId;
    }

    public struct CreateRoomRequest
    {
        public string roomName;
        public uint maxUsers;
        public uint questionCount;
        public uint answerTimeout;
    }

    //structs for the responses

    public struct LoginResponse
    {
        public uint status;
    }

    public struct SignupResponse
    {
        public uint status;
    }

    public struct ErrorResponse
    {
        public string message;
    }

    public struct LogoutResponse
    {
        public uint status;
    }

    public struct JoinRoomResponse
    {
        public uint status;
    }

    public struct CreateRoomResponse
    {
        public uint status;
    }

    public struct GetPlayersInRoomResponse
    {
        public List<string> players;
    }

    public struct GetHighScoreResponse
    {
        public uint status;
        public List<string> statistics;
    }

    public struct GetPersonalStatsResponse
    {
        public uint status;
        public List<string> statistics;
    }
}
