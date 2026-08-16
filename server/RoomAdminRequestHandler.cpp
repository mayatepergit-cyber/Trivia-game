#include "RoomAdminRequestHandler.h"
#include "RequestHandlerFactory.h"
#include "RoomManager.h"
#include "JsonRequestPacketDeserializer.h"
#include "GameRequestHandler.h"

RoomAdminRequestHandler::RoomAdminRequestHandler(LoggedUser user, Room& room, RoomManager& roomManager, RequestHandlerFactory& handleFactory) :
    m_room(room), m_user(user), m_roomManager(roomManager), m_handleFactory(handleFactory)
{
}

RoomAdminRequestHandler::~RoomAdminRequestHandler()
{
}

bool RoomAdminRequestHandler::isRequestRelevant(const RequestInfo& req)
{
    return CLOSE_ROOM_REQUEST_CODE == req.id ||
        START_GAME_REQUEST_CODE == req.id ||
        GET_ROOM_STATE_REQUEST_CODE == req.id ||
        GET_QUESTION_REQUEST_CODE == req.id ||
        SUBMIT_ANSWER_REQUEST_CODE == req.id;

}

RequestResult RoomAdminRequestHandler::closeRoom(RequestInfo r)
{
    RequestResult requestResult;

    //delete the room from the room manager
    this->m_roomManager.deleteRoom(this->m_room.getRoomData().id);

    CloseRoomResponse closeRoomResponse{ VALID };

    //send response back
    requestResult.response = JsonResponsePacketSerializer::serializerResponse(closeRoomResponse);
    requestResult.newHandler = this->m_handleFactory.createMenuRequestHandler(this->m_user);

    return requestResult;

}

RequestResult RoomAdminRequestHandler::startGame(RequestInfo r)
{
    RequestResult requestResult;

    //update the room status to playing
    RoomData UpdateroomData{
        this->m_room.getRoomData().id,
        this->m_room.getRoomData().name,
        this->m_room.getRoomData().maxPlayers,
        this->m_room.getRoomData().numOfQuestionsInGame,
        this->m_room.getRoomData().timePerQuestion,
        PLAYING
    };

    this->m_room.setRoomData(UpdateroomData);


    //create the game in the game manager
    this->m_handleFactory.getGameManager().createGame(this->m_room);

    StartGameResponse startGameResponse{ VALID };

    requestResult.response = JsonResponsePacketSerializer::serializerResponse(startGameResponse);
    requestResult.newHandler = this->m_handleFactory.createGameRequestHandler(this->m_user, this->m_room.getRoomData().id);

    return requestResult;

}

RequestResult RoomAdminRequestHandler::getRoomState(RequestInfo r)
{
    RequestResult requestResult;

    int status = this->m_roomManager.getRoomState(this->m_room.getRoomData().id);

    GetRoomStateResponse getRoomStateResponse{
        status,
        this->m_room.getRoomData().status,
        this->m_room.getRoomData().numOfQuestionsInGame,
        this->m_room.getRoomData().timePerQuestion,
        this->m_room.getAllUsers()
    };

    requestResult.response = JsonResponsePacketSerializer::serializerResponse(getRoomStateResponse);
    requestResult.newHandler = this;

    return requestResult;

}

RequestResult RoomAdminRequestHandler::getQuestion(RequestInfo r)
{
    RequestResult requestResult;

    //this is a placeholder question, not used in the real game flow
    GetQuestionResponse getQuestionResponse;
    getQuestionResponse.status = VALID;
    getQuestionResponse.question = "What is the capital of France?";
    getQuestionResponse.answers[1] = "Paris";
    getQuestionResponse.answers[2] = "London";
    getQuestionResponse.answers[3] = "Rome";
    getQuestionResponse.answers[4] = "Madrid";

    requestResult.response = JsonResponsePacketSerializer::serializeResponse(getQuestionResponse);
    requestResult.newHandler = this;

    return requestResult;

}

RequestResult RoomAdminRequestHandler::submitAnswer(RequestInfo r)
{
    RequestResult requestResult;

    try
    {
        SubmitAnswerRequest submitAnswerRequest =
            JsonRequestPacketDeserializer::deserializeSubmitAnswerRequest(r.buffer.data(), (int)r.buffer.size());

        SubmitAnswerResponse submitAnswerResponse;
        submitAnswerResponse.status = VALID;
        submitAnswerResponse.correctAnswerId = 1;

        requestResult.response = JsonResponsePacketSerializer::serializeResponse(submitAnswerResponse);
        requestResult.newHandler = this;

    }
    catch (...)
    {
        ErrorResponse errorResponse;
        errorResponse.message = "Submit answer failed";

        requestResult.response = JsonResponsePacketSerializer::serializeResponse(errorResponse);
        requestResult.newHandler = this;

    }

    return requestResult;

}

RequestResult RoomAdminRequestHandler::handleRequest(const RequestInfo& req)
{
    switch (req.id)
    {
    case CLOSE_ROOM_REQUEST_CODE:
        return closeRoom(req);

    case START_GAME_REQUEST_CODE:
        return startGame(req);

    case GET_ROOM_STATE_REQUEST_CODE:
        return getRoomState(req);

    case GET_QUESTION_REQUEST_CODE:
        return getQuestion(req);

    case SUBMIT_ANSWER_REQUEST_CODE:
        return submitAnswer(req);

    }

    RequestResult result;

    ErrorResponse errorResponse;
    errorResponse.message = "Invalid request type";

    result.response = JsonResponsePacketSerializer::serializeResponse(errorResponse);
    result.newHandler = this;

    return result;

}
