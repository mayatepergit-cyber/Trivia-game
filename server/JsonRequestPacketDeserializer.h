#pragma once

#include "Requests.h"

class JsonRequestPacketDeserializer
{
public:
    static LoginRequest deserializeLoginRequest(const char* buffer, int len);
    static SignupRequest deserializeSignupRequest(const char* buffer, int len);

    static GetPlayersInRoomRequest deserializeGetPlayersInRoomRequest(const char* buffer, int len);
    static JoinRoomRequest deserializeJoinRoomRequest(const char* buffer, int len);
    static CreateRoomRequest deserializeCreateRoomRequest(const char* buffer, int len);

    static SubmitAnswerRequest deserializeSubmitAnswerRequest(const char* buffer, int len);

private:
    JsonRequestPacketDeserializer();

};
