#pragma once

#include "Room.h"
#include "LoggedUser.h"
#include "IRequestHandler.h"
#include "MenuRequestHandler.h"

class RequestHandlerFactory;
class RoomManager;

class RoomMemberRequestHandler : public IRequestHandler
{
public:
    RoomMemberRequestHandler(LoggedUser user, Room& room, RoomManager& roomManager, RequestHandlerFactory& handleFactory);
    ~RoomMemberRequestHandler();

    //check if the request code is valid for a room member
    virtual bool isRequestRelevant(const RequestInfo& request) override;

    //handle room member requests
    virtual RequestResult handleRequest(const RequestInfo& request) override;

    RequestResult handleGameRequest(RequestInfo req);

    RequestResult getRoomState(RequestInfo req);
    RequestResult leaveRoom(RequestInfo req);

    RequestResult getQuestion(RequestInfo req);
    RequestResult submitAnswer(RequestInfo req);

private:
    unsigned int m_roomId;
    LoggedUser m_user;
    RoomManager& m_roomManager;
    RequestHandlerFactory& m_handleFactory;

};
