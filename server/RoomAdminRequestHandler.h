#pragma once

#include "Room.h"
#include "LoggedUser.h"
#include "IRequestHandler.h"
#include "MenuRequestHandler.h"

class RequestHandlerFactory;
class RoomManager;

class RoomAdminRequestHandler : public IRequestHandler
{
public:
    RoomAdminRequestHandler(LoggedUser user, Room& room, RoomManager& roomManager, RequestHandlerFactory& handleFactory);
    ~RoomAdminRequestHandler();

    //check if the request code is valid for admin
    virtual bool isRequestRelevant(const RequestInfo& request) override;

    //handle admin requests like close room and start game
    virtual RequestResult handleRequest(const RequestInfo& request) override;

private:
    Room& m_room;
    LoggedUser m_user;
    RoomManager& m_roomManager;
    RequestHandlerFactory& m_handleFactory;

    RequestResult closeRoom(RequestInfo r);
    RequestResult startGame(RequestInfo r);
    RequestResult getRoomState(RequestInfo r);
    RequestResult getQuestion(RequestInfo r);
    RequestResult submitAnswer(RequestInfo r);

};
