#include "JsonRequestPacketDeserializer.h"

JsonRequestPacketDeserializer::JsonRequestPacketDeserializer()
{
}

LoginRequest JsonRequestPacketDeserializer::deserializeLoginRequest(const char* buffer, int len)
{
    std::string data(buffer, len);
    json jsonData = json::parse(data);

    LoginRequest req;

    //get login fields from json
    req.username = jsonData["username"].get<std::string>();
    req.password = jsonData["password"].get<std::string>();

    return req;

}

SignupRequest JsonRequestPacketDeserializer::deserializeSignupRequest(const char* buffer, int len)
{
    std::string data(buffer, len);
    json jsonData = json::parse(data);

    SignupRequest req;

    //get signup fields from json
    req.username = jsonData["username"].get<std::string>();
    req.password = jsonData["password"].get<std::string>();
    req.email = jsonData["email"].get<std::string>();

    return req;

}

GetPlayersInRoomRequest JsonRequestPacketDeserializer::deserializeGetPlayersInRoomRequest(const char* buffer, int len)
{
    std::string data(buffer, len);
    json jsonData = json::parse(data);

    GetPlayersInRoomRequest req;

    //get room id from json
    req.roomId = jsonData["roomId"].get<unsigned int>();

    return req;

}

JoinRoomRequest JsonRequestPacketDeserializer::deserializeJoinRoomRequest(const char* buffer, int len)
{
    std::string data(buffer, len);
    json jsonData = json::parse(data);

    JoinRoomRequest req;

    //get room id from json
    req.roomId = jsonData["roomId"].get<unsigned int>();

    return req;

}

CreateRoomRequest JsonRequestPacketDeserializer::deserializeCreateRoomRequest(const char* buffer, int len)
{
    std::string data(buffer, len);
    json jsonData = json::parse(data);

    CreateRoomRequest req;

    //get room creation data from json
    req.roomName = jsonData["roomName"].get<std::string>();
    req.questionCount = jsonData["questionCount"].get<unsigned int>();
    req.maxUsers = jsonData["maxUsers"].get<unsigned int>();
    req.answerTimeout = jsonData["answerTimeout"].get<unsigned int>();

    return req;

}

SubmitAnswerRequest JsonRequestPacketDeserializer::deserializeSubmitAnswerRequest(const char* buffer, int len)
{
    std::string data(buffer, len);
    json jsonData = json::parse(data);

    SubmitAnswerRequest req;

    //support both answerID and answerId as field names
    if (jsonData.contains("answerID"))
    {
        req.answerID = jsonData["answerID"].get<unsigned int>();

    }
    else
    {
        req.answerID = jsonData["answerId"].get<unsigned int>();

    }

    if (jsonData.contains("answerTime"))
    {
        req.answerTime = jsonData["answerTime"].get<unsigned int>();

    }
    else
    {
        req.answerTime = 0;

    }

    return req;

}
