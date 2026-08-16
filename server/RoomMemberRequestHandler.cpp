#include "RoomMemberRequestHandler.h"
#include "RequestHandlerFactory.h"
#include "RoomManager.h"
#include "JsonRequestPacketDeserializer.h"
#include "GameRequestHandler.h"

RoomMemberRequestHandler::RoomMemberRequestHandler(LoggedUser user, Room& room, RoomManager& roomManager, RequestHandlerFactory& handleFactory) :
    m_roomId(room.getRoomData().id), m_user(user), m_roomManager(roomManager), m_handleFactory(handleFactory)
{
}

RoomMemberRequestHandler::~RoomMemberRequestHandler()
{
}

bool RoomMemberRequestHandler::isRequestRelevant(const RequestInfo& req)
{
    return req.id == LEAVE_ROOM_REQUEST_CODE ||
        req.id == GET_ROOM_STATE_REQUEST_CODE ||
        req.id == GET_QUESTION_REQUEST_CODE ||
        req.id == SUBMIT_ANSWER_REQUEST_CODE ||
        req.id == LEAVE_GAME_REQUEST_CODE ||
        req.id == GET_GAME_RESULTS_REQUEST_CODE;

}

RequestResult RoomMemberRequestHandler::handleRequest(const RequestInfo& request)
{
    switch (request.id)
    {
    case GET_ROOM_STATE_REQUEST_CODE:
        return getRoomState(request);

    case LEAVE_ROOM_REQUEST_CODE:
        return leaveRoom(request);

    case GET_QUESTION_REQUEST_CODE:
        return getQuestion(request);

    case SUBMIT_ANSWER_REQUEST_CODE:
        return submitAnswer(request);

    case LEAVE_GAME_REQUEST_CODE:
        return handleGameRequest(request);

    case GET_GAME_RESULTS_REQUEST_CODE:
        return handleGameRequest(request);

    }

    RequestResult result;

    ErrorResponse errorResponse;
    errorResponse.message = "Invalid request type";

    result.response = JsonResponsePacketSerializer::serializeResponse(errorResponse);
    result.newHandler = this;

    return result;

}

RequestResult RoomMemberRequestHandler::handleGameRequest(RequestInfo req)
{
    //forward the request to the game handler
    IRequestHandler* gameHandler =
        this->m_handleFactory.createGameRequestHandler(this->m_user, this->m_roomId);

    return gameHandler->handleRequest(req);

}

RequestResult RoomMemberRequestHandler::getRoomState(RequestInfo r)
{
    RequestResult requestResult;

    //always get the real room from RoomManager
    Room* room = this->m_roomManager.getRoom(this->m_roomId);

    if (room == nullptr)
    {
        //the admin probably closed the room
        ErrorResponse errorResponse;
        errorResponse.message = "Room was closed by admin";

        requestResult.response = JsonResponsePacketSerializer::serializeResponse(errorResponse);
        requestResult.newHandler = this->m_handleFactory.createMenuRequestHandler(this->m_user);

        return requestResult;

    }

    int status = this->m_roomManager.getRoomState(this->m_roomId);

    GetRoomStateResponse getRoomStateResponse{
        status,
        room->getRoomData().status,
        room->getRoomData().numOfQuestionsInGame,
        room->getRoomData().timePerQuestion,
        room->getAllUsers()
    };

    requestResult.response = JsonResponsePacketSerializer::serializerResponse(getRoomStateResponse);
    requestResult.newHandler = this;

    return requestResult;

}

RequestResult RoomMemberRequestHandler::leaveRoom(RequestInfo req)
{
    RequestResult requestResult;

    Room* room = this->m_roomManager.getRoom(this->m_roomId);

    if (room != nullptr)
    {
        //try to remove user from the room
        room->removeUser(this->m_user);

    }

    LeaveRoomResponse leaveRoomResponse{ VALID };

    requestResult.response = JsonResponsePacketSerializer::serializerResponse(leaveRoomResponse);
    requestResult.newHandler = this->m_handleFactory.createMenuRequestHandler(this->m_user);

    return requestResult;

}

RequestResult RoomMemberRequestHandler::getQuestion(RequestInfo req)
{
    //forward to the game handler
    IRequestHandler* gameHandler =
        this->m_handleFactory.createGameRequestHandler(this->m_user, this->m_roomId);

    return gameHandler->handleRequest(req);

}

RequestResult RoomMemberRequestHandler::submitAnswer(RequestInfo req)
{
    //forward to the game handler
    IRequestHandler* gameHandler =
        this->m_handleFactory.createGameRequestHandler(this->m_user, this->m_roomId);

    return gameHandler->handleRequest(req);

}
