#pragma once

#include <string>
#include <vector>
#include <ctime>
#include "json.hpp"

using json = nlohmann::json;

class IRequestHandler;

typedef struct RequestInfo
{
    unsigned char id;
    time_t rt;
    std::vector<char> buffer;
} RequestInfo;

typedef struct LoginRequest
{
    std::string username;
    std::string password;
} LoginRequest;

typedef struct SignupRequest
{
    std::string username;
    std::string password;
    std::string email;
} SignupRequest;

typedef struct GetPlayersInRoomRequest
{
    unsigned int roomId;
} GetPlayersInRoomRequest;

typedef struct JoinRoomRequest
{
    unsigned int roomId;
} JoinRoomRequest;

typedef struct CreateRoomRequest
{
    std::string roomName;
    unsigned int maxUsers;
    unsigned int questionCount;
    unsigned int answerTimeout;
} CreateRoomRequest;

typedef struct CloseRoomRequest
{
    unsigned int status;
} CloseRoomRequest;

typedef struct LeaveRoomRequset
{
    unsigned int status;
} LeaveRoomRequset;

typedef struct StartGameRequest
{
    unsigned int status;
} StartGameRequest;

typedef struct GetRoomStateRequest
{
    unsigned int status;
} GetRoomStateRequest;

typedef struct SubmitAnswerRequest
{
    unsigned int answerID;
    unsigned int answerTime;
} SubmitAnswerRequest;


typedef struct RequestResult
{
    std::vector<char> response;
    IRequestHandler* newHandler;
} RequestResult;
