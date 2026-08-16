#pragma once

#include "IRequestHandler.h"
#include "LoggedUser.h"
#include "RoomManager.h"
#include "StatisticsManager.h"

class RequestHandlerFactory;

class MenuRequestHandler : public IRequestHandler
{
public:
    MenuRequestHandler(
        LoggedUser user,
        RoomManager& roomManager,
        StatisticsManager& statisticsManager,
        RequestHandlerFactory& handlerFactory);

    virtual ~MenuRequestHandler();

    virtual bool isRequestRelevant(const RequestInfo& request) override;
    virtual RequestResult handleRequest(const RequestInfo& request) override;

private:
    LoggedUser m_user;
    RoomManager& m_roomManager;
    StatisticsManager& m_statisticsManager;
    RequestHandlerFactory& m_handlerFactory;

    RequestResult signout(const RequestInfo& request);
    RequestResult getRooms(const RequestInfo& request);
    RequestResult getPlayersInRoom(const RequestInfo& request);
    RequestResult getPersonalStats(const RequestInfo& request);
    RequestResult getHighScore(const RequestInfo& request);
    RequestResult joinRoom(const RequestInfo& request);
    RequestResult createRoom(const RequestInfo& request);

    RequestResult buildErrorResult(const std::string& message);

};
