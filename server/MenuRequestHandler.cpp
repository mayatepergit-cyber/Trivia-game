#include "MenuRequestHandler.h"
#include "RequestHandlerFactory.h"
#include "LoginRequestHandler.h"
#include "RoomAdminRequestHandler.h"
#include "RoomMemberRequestHandler.h"
#include "JsonRequestPacketDeserializer.h"
#include "JsonResponsePacketSerializer.h"
#include "protocol.h"
#include <exception>
#include <iostream>
#include <stdexcept>

MenuRequestHandler::MenuRequestHandler(
    LoggedUser user,
    RoomManager& roomManager,
    StatisticsManager& statisticsManager,
    RequestHandlerFactory& handlerFactory)
    : m_user(user),
    m_roomManager(roomManager),
    m_statisticsManager(statisticsManager),
    m_handlerFactory(handlerFactory)
{
}

MenuRequestHandler::~MenuRequestHandler()
{
}

bool MenuRequestHandler::isRequestRelevant(const RequestInfo& request)
{
    //menu handler handles only menu requests
    return request.id == LOGOUT_REQUEST_CODE ||
        request.id == GET_ROOMS_REQUEST_CODE ||
        request.id == GET_PLAYERS_IN_ROOM_REQUEST_CODE ||
        request.id == JOIN_ROOM_REQUEST_CODE ||
        request.id == CREATE_ROOM_REQUEST_CODE ||
        request.id == HIGH_SCORE_REQUEST_CODE ||
        request.id == PERSONAL_STATS_REQUEST_CODE;

}

RequestResult MenuRequestHandler::handleRequest(const RequestInfo& request)
{
    try
    {
        //check if this request belongs to this handler
        if (!isRequestRelevant(request))
        {
            return buildErrorResult("Invalid request type");

        }

        if (request.id == LOGOUT_REQUEST_CODE)
        {
            return signout(request);

        }

        if (request.id == GET_ROOMS_REQUEST_CODE)
        {
            return getRooms(request);

        }

        if (request.id == GET_PLAYERS_IN_ROOM_REQUEST_CODE)
        {
            return getPlayersInRoom(request);

        }

        if (request.id == JOIN_ROOM_REQUEST_CODE)
        {
            return joinRoom(request);

        }

        if (request.id == CREATE_ROOM_REQUEST_CODE)
        {
            return createRoom(request);

        }

        if (request.id == HIGH_SCORE_REQUEST_CODE)
        {
            return getHighScore(request);

        }

        if (request.id == PERSONAL_STATS_REQUEST_CODE)
        {
            return getPersonalStats(request);

        }

    }
    catch (const nlohmann::json::exception& e)
    {
        std::cout << "Invalid json in menu request: " << e.what() << std::endl;
        return buildErrorResult("Invalid json in request");

    }
    catch (const std::exception& e)
    {
        std::cout << e.what() << std::endl;
        return buildErrorResult(e.what());

    }

    return buildErrorResult("Unknown request");

}

RequestResult MenuRequestHandler::signout(const RequestInfo& request)
{
    RequestResult result;
    LogoutResponse response;

    //logout the current user through the login manager
    m_handlerFactory.getLoginManager().logout(m_user.getUsername());

    response.status = 1;

    result.response = JsonResponsePacketSerializer::serializeResponse(response);
    result.newHandler = m_handlerFactory.createLoginRequestHandler();

    return result;

}

RequestResult MenuRequestHandler::getRooms(const RequestInfo& request)
{
    RequestResult result;

    GetRoomsResponse response;
    response.status = 1;

    std::vector<RoomData> rooms = this->m_roomManager.getRooms();

    for (unsigned int i = 0; i < rooms.size(); i++)
    {
        Room* room = this->m_roomManager.getRoom(rooms[i].id);

        if (room == nullptr)
        {
            continue;

        }

        //show every room that is still waiting for players
        if (room->getRoomData().status == WAITING)
        {
            response.rooms.push_back(room->getRoomData());

        }

    }

    result.response = JsonResponsePacketSerializer::serializeResponse(response);
    result.newHandler = this;

    return result;

}

RequestResult MenuRequestHandler::getPlayersInRoom(const RequestInfo& request)
{
    RequestResult result;
    GetPlayersInRoomResponse response;

    //get the wanted room id from json
    GetPlayersInRoomRequest roomRequest =
        JsonRequestPacketDeserializer::deserializeGetPlayersInRoomRequest(
            request.buffer.data(),
            (int)request.buffer.size());

    Room* room = m_roomManager.getRoom(roomRequest.roomId);

    if (room == nullptr)
    {
        throw std::runtime_error("Room was not found");

    }

    response.players = room->getAllUsers();

    result.response = JsonResponsePacketSerializer::serializeResponse(response);
    result.newHandler = this;

    return result;

}

RequestResult MenuRequestHandler::getPersonalStats(const RequestInfo& request)
{
    RequestResult result;
    getPersonalStatsResponse response;

    //get statistics for the current user
    response.status = 1;
    response.statistics = m_statisticsManager.getUserStatistics(m_user.getUsername());

    result.response = JsonResponsePacketSerializer::serializeResponse(response);
    result.newHandler = this;

    return result;

}

RequestResult MenuRequestHandler::getHighScore(const RequestInfo& request)
{
    RequestResult result;
    getHighScoreResponse response;  

    //get the high score table
    response.status = 1;
    response.statistics = m_statisticsManager.getHighScore();

    result.response = JsonResponsePacketSerializer::serializeResponse(response);
    result.newHandler = this;

    return result;

}

RequestResult MenuRequestHandler::joinRoom(const RequestInfo& request)
{
    RequestResult result;
    JoinRoomResponse response;

    //get room id from json
    JoinRoomRequest joinRequest =
        JsonRequestPacketDeserializer::deserializeJoinRoomRequest(
            request.buffer.data(),
            (int)request.buffer.size());

    Room* room = this->m_roomManager.getRoom(joinRequest.roomId);

    if (room == nullptr)
    {
        ErrorResponse errorResponse;
        errorResponse.message = "Room was not found";

        result.response = JsonResponsePacketSerializer::serializeResponse(errorResponse);
        result.newHandler = this;

        return result;

    }

    //do not allow joining a room that already started or closed
    if (room->getRoomData().status != WAITING)
    {
        ErrorResponse errorResponse;
        errorResponse.message = "This room is no longer available";

        result.response = JsonResponsePacketSerializer::serializeResponse(errorResponse);
        result.newHandler = this;

        return result;

    }

    //do not allow joining a full room
    if (room->getAllUsers().size() >= room->getRoomData().maxPlayers)
    {
        ErrorResponse errorResponse;
        errorResponse.message = "This room is already full";

        result.response = JsonResponsePacketSerializer::serializeResponse(errorResponse);
        result.newHandler = this;

        return result;

    }

    room->addUser(this->m_user);

    response.status = 1;

    result.response = JsonResponsePacketSerializer::serializeResponse(response);
    result.newHandler = this->m_handlerFactory.creaeteRoomMemberRequestHandler(this->m_user, *room);

    return result;

}

RequestResult MenuRequestHandler::createRoom(const RequestInfo& request)
{
    RequestResult result;
    CreateRoomResponse response;
    RoomData roomData;

    //get room creation data from json
    CreateRoomRequest createRequest =
        JsonRequestPacketDeserializer::deserializeCreateRoomRequest(
            request.buffer.data(),
            (int)request.buffer.size());

    roomData.id = 0;
    roomData.name = createRequest.roomName;
    roomData.maxPlayers = createRequest.maxUsers;
    roomData.numOfQuestionsInGame = createRequest.questionCount;
    roomData.timePerQuestion = createRequest.answerTimeout;
    roomData.status = WAITING;

    //create the room in the room manager
    m_roomManager.createRoom(m_user, roomData);

    response.status = 1;

    result.response = JsonResponsePacketSerializer::serializeResponse(response);

    //find the room that was just created (search by name because id is assigned inside)
    Room* createdRoom = nullptr;
    std::vector<RoomData> rooms = m_roomManager.getRooms();

    for (unsigned int i = 0; i < rooms.size(); i++)
    {
        if (rooms[i].name == roomData.name)
        {
            createdRoom = m_roomManager.getRoom(rooms[i].id);

        }

    }

    if (createdRoom == nullptr)
    {
        throw std::runtime_error("Created room was not found");

    }

    //after creating a room, the user becomes the room admin
    result.newHandler = m_handlerFactory.createRoomAdminRequestHandler(m_user, *createdRoom);

    return result;

}

RequestResult MenuRequestHandler::buildErrorResult(const std::string& message)
{
    RequestResult result;
    ErrorResponse response;

    //build error response
    response.message = message;

    result.response = JsonResponsePacketSerializer::serializeResponse(response);
    result.newHandler = this;

    return result;

}
