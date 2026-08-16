#pragma once

#include <vector>
#include <string>
#include "Responses.h"

typedef std::vector<char> Buffer;

class JsonResponsePacketSerializer
{
public:
    static Buffer serializeResponse(const LoginResponse& response);
    static Buffer serializeResponse(const SignupResponse& response);
    static Buffer serializeResponse(const ErrorResponse& response);

    static Buffer serializeResponse(const LogoutResponse& response);
    static Buffer serializeResponse(const GetRoomsResponse& response);
    static Buffer serializeResponse(const GetPlayersInRoomResponse& response);
    static Buffer serializeResponse(const JoinRoomResponse& response);
    static Buffer serializeResponse(const CreateRoomResponse& response);
    static Buffer serializeResponse(const getHighScoreResponse& response);
    static Buffer serializeResponse(const getPersonalStatsResponse& response);

    static Buffer serializerResponse(GetRoomStateResponse& response);
    static Buffer serializerResponse(LeaveRoomResponse& response);
    static Buffer serializerResponse(CloseRoomResponse& response);
    static Buffer serializerResponse(StartGameResponse& response);

    static Buffer serializeResponse(const GetGameResultsResponse& response);
    static Buffer serializeResponse(const SubmitAnswerResponse& response);
    static Buffer serializeResponse(const GetQuestionResponse& response);
    static Buffer serializeResponse(const LeaveGameResponse& response);

private:
    static Buffer buildResponseBuffer(unsigned char code, const std::string& jsonString);
    static Buffer intToBytes(unsigned int number);

};
