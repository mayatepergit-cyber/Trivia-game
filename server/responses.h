#pragma once

#include <string>
#include <vector>
#include <map>
#include "Room.h"

struct LoginResponse
{
    unsigned int status;
};

struct SignupResponse
{
    unsigned int status;
};

struct ErrorResponse
{
    std::string message;
};

struct LogoutResponse
{
    unsigned int status;
};

struct JoinRoomResponse
{
    unsigned int status;
};

struct CreateRoomResponse
{
    unsigned int status;
};

struct GetPlayersInRoomResponse
{
    std::vector<std::string> players;
};

struct GetRoomsResponse
{
    unsigned int status;
    std::vector<RoomData> rooms;
};

struct getHighScoreResponse
{
    unsigned int status;
    std::vector<std::string> statistics;
};

struct getPersonalStatsResponse
{
    unsigned int status;
    std::vector<std::string> statistics;
};


typedef struct CloseRoomResponse
{
    unsigned int status;
} CloseRoomResponse;


typedef struct StartGameResponse
{
    unsigned int status;
} StartGameResponse;


typedef struct GetRoomStateResponse
{
    unsigned int status;
    bool gameStarted;
    unsigned int questionNum;
    unsigned int answerTime;
    std::vector<std::string> players;
} GetRoomStateResponse;


typedef struct LeaveRoomResponse
{
    unsigned int status;
} LeaveRoomResponse;


typedef struct PlayerResults
{
    std::string username;
    unsigned int correctAnswerCount;
    unsigned int wrongAnswerCount;
    double averageAnswerTime;
} PlayerResults;


struct GetGameResultsResponse
{
    unsigned int status;
    std::vector<PlayerResults> results;
};


struct SubmitAnswerResponse
{
    unsigned int status;
    unsigned int correctAnswerId;
};


struct GetQuestionResponse
{
    unsigned int status;
    std::string question;
    std::map<unsigned int, std::string> answers;
};


struct LeaveGameResponse
{
    unsigned int status;
};
