#include "JsonResponsePacketSerializer.h"
#include "protocol.h"
#include "json.hpp"

Buffer JsonResponsePacketSerializer::serializeResponse(const LoginResponse& response)
{
    //create the JSON object for login response
    nlohmann::json jsonResponse;
    jsonResponse["status"] = response.status;

    return buildResponseBuffer(LOGIN_RESPONSE_CODE, jsonResponse.dump());

}

Buffer JsonResponsePacketSerializer::serializeResponse(const SignupResponse& response)
{
    //create the JSON object for signup response
    nlohmann::json jsonResponse;
    jsonResponse["status"] = response.status;

    return buildResponseBuffer(SIGNUP_RESPONSE_CODE, jsonResponse.dump());

}

Buffer JsonResponsePacketSerializer::serializeResponse(const ErrorResponse& response)
{
    //create the JSON object for error response
    nlohmann::json jsonResponse;
    jsonResponse["message"] = response.message;

    return buildResponseBuffer(ERROR_RESPONSE_CODE, jsonResponse.dump());

}

Buffer JsonResponsePacketSerializer::serializeResponse(const LogoutResponse& response)
{
    //create the JSON object for logout response
    nlohmann::json jsonResponse;
    jsonResponse["status"] = response.status;

    return buildResponseBuffer(LOGOUT_RESPONSE_CODE, jsonResponse.dump());

}

Buffer JsonResponsePacketSerializer::serializeResponse(const GetRoomsResponse& response)
{
    //create the JSON object for get rooms response
    nlohmann::json jsonResponse;

    jsonResponse["status"] = response.status;
    jsonResponse["rooms"] = nlohmann::json::array();

    //convert every RoomData object to a JSON object
    for (unsigned int i = 0; i < response.rooms.size(); i++)
    {
        nlohmann::json roomJson;

        roomJson["id"] = response.rooms[i].id;
        roomJson["name"] = response.rooms[i].name;
        roomJson["maxPlayers"] = response.rooms[i].maxPlayers;
        roomJson["numOfQuestionsInGame"] = response.rooms[i].numOfQuestionsInGame;
        roomJson["timePerQuestion"] = response.rooms[i].timePerQuestion;
        roomJson["status"] = response.rooms[i].status;

        jsonResponse["rooms"].push_back(roomJson);

    }

    return buildResponseBuffer(GET_ROOMS_RESPONSE_CODE, jsonResponse.dump());

}

Buffer JsonResponsePacketSerializer::serializeResponse(const GetPlayersInRoomResponse& response)
{
    //create the JSON object for players in room response
    nlohmann::json jsonResponse;

    jsonResponse["players"] = response.players;

    return buildResponseBuffer(GET_PLAYERS_IN_ROOM_RESPONSE_CODE, jsonResponse.dump());

}

Buffer JsonResponsePacketSerializer::serializeResponse(const JoinRoomResponse& response)
{
    //create the JSON object for join room response
    nlohmann::json jsonResponse;
    jsonResponse["status"] = response.status;

    return buildResponseBuffer(JOIN_ROOM_RESPONSE_CODE, jsonResponse.dump());

}

Buffer JsonResponsePacketSerializer::serializeResponse(const CreateRoomResponse& response)
{
    //create the JSON object for create room response
    nlohmann::json jsonResponse;
    jsonResponse["status"] = response.status;

    return buildResponseBuffer(CREATE_ROOM_RESPONSE_CODE, jsonResponse.dump());

}

Buffer JsonResponsePacketSerializer::serializeResponse(const getHighScoreResponse& response)
{
    //create the JSON object for high score response
    nlohmann::json jsonResponse;

    jsonResponse["status"] = response.status;
    jsonResponse["statistics"] = response.statistics;

    return buildResponseBuffer(HIGH_SCORE_RESPONSE_CODE, jsonResponse.dump());

}

Buffer JsonResponsePacketSerializer::serializeResponse(const getPersonalStatsResponse& response)
{
    //create the JSON object for personal statistics response
    nlohmann::json jsonResponse;

    jsonResponse["status"] = response.status;
    jsonResponse["statistics"] = response.statistics;

    return buildResponseBuffer(PERSONAL_STATS_RESPONSE_CODE, jsonResponse.dump());

}

Buffer JsonResponsePacketSerializer::serializerResponse(GetRoomStateResponse& response)
{
    //create the JSON object for get room state response
    nlohmann::json jsonResponse;

    jsonResponse["status"] = response.status;
    jsonResponse["answerTime"] = response.answerTime;
    jsonResponse["gameStarted"] = response.gameStarted;
    jsonResponse["players"] = response.players;
    jsonResponse["questionNum"] = response.questionNum;

    return buildResponseBuffer(GET_ROOM_STATE_RESPONSE_CODE, jsonResponse.dump());

}

Buffer JsonResponsePacketSerializer::serializerResponse(LeaveRoomResponse& response)
{
    //create the JSON object for leave room response
    nlohmann::json jsonResponse;

    jsonResponse["status"] = response.status;

    return buildResponseBuffer(LEAVE_ROOM_RESPONSE_CODE, jsonResponse.dump());

}

Buffer JsonResponsePacketSerializer::serializerResponse(CloseRoomResponse& response)
{
    //create the JSON object for close room response
    nlohmann::json jsonResponse;

    jsonResponse["status"] = response.status;

    return buildResponseBuffer(CLOSE_ROOM_RESPONSE_CODE, jsonResponse.dump());

}

Buffer JsonResponsePacketSerializer::serializerResponse(StartGameResponse& response)
{
    //create the JSON object for start game response
    nlohmann::json jsonResponse;

    jsonResponse["status"] = response.status;

    return buildResponseBuffer(START_GAME_RESPONSE_CODE, jsonResponse.dump());

}

Buffer JsonResponsePacketSerializer::serializeResponse(const GetGameResultsResponse& response)
{
    //create the JSON object for game results response
    nlohmann::json jsonResponse;

    jsonResponse["status"] = response.status;
    jsonResponse["results"] = nlohmann::json::array();

    //convert every PlayerResults object to JSON
    for (unsigned int i = 0; i < response.results.size(); i++)
    {
        nlohmann::json playerJson;

        playerJson["Username"] = response.results[i].username;
        playerJson["CorrectAnswersCount"] = response.results[i].correctAnswerCount;
        playerJson["WrongAnswersCount"] = response.results[i].wrongAnswerCount;
        playerJson["averageAnswerTime"] = response.results[i].averageAnswerTime;

        jsonResponse["results"].push_back(playerJson);

    }

    return buildResponseBuffer(GET_GAME_RESULTS_RESPONSE_CODE, jsonResponse.dump());

}

Buffer JsonResponsePacketSerializer::serializeResponse(const SubmitAnswerResponse& response)
{
    //create the JSON object for submit answer response
    nlohmann::json jsonResponse;

    jsonResponse["status"] = response.status;
    jsonResponse["correctAnswerId"] = response.correctAnswerId;

    return buildResponseBuffer(SUBMIT_ANSWER_RESPONSE_CODE, jsonResponse.dump());

}

Buffer JsonResponsePacketSerializer::serializeResponse(const GetQuestionResponse& response)
{
    //create the JSON object for get question response
    nlohmann::json jsonResponse;

    jsonResponse["status"] = response.status;
    jsonResponse["question"] = response.question;
    jsonResponse["answers"] = nlohmann::json::object();

    //convert answers map to JSON object
    for (std::map<unsigned int, std::string>::const_iterator it = response.answers.begin();
        it != response.answers.end();
        ++it)
    {
        jsonResponse["answers"][std::to_string(it->first)] = it->second;

    }

    return buildResponseBuffer(GET_QUESTION_RESPONSE_CODE, jsonResponse.dump());

}

Buffer JsonResponsePacketSerializer::serializeResponse(const LeaveGameResponse& response)
{
    //create the JSON object for leave game response
    nlohmann::json jsonResponse;

    jsonResponse["status"] = response.status;

    return buildResponseBuffer(LEAVE_GAME_RESPONSE_CODE, jsonResponse.dump());

}

Buffer JsonResponsePacketSerializer::buildResponseBuffer(unsigned char messageCode, const std::string& jsonString)
{
    Buffer buffer;

    //add the message code as the first byte
    buffer.push_back(messageCode);

    //add the JSON size as 4 bytes
    Buffer sizeBytes = intToBytes((unsigned int)jsonString.size());
    buffer.insert(buffer.end(), sizeBytes.begin(), sizeBytes.end());

    //add the JSON content itself
    buffer.insert(buffer.end(), jsonString.begin(), jsonString.end());

    return buffer;

}

Buffer JsonResponsePacketSerializer::intToBytes(unsigned int number)
{
    Buffer bytes(4);

    //split the number into 4 bytes
    bytes[0] = (number >> 24) & 0xFF;
    bytes[1] = (number >> 16) & 0xFF;
    bytes[2] = (number >> 8) & 0xFF;
    bytes[3] = number & 0xFF;

    return bytes;

}
