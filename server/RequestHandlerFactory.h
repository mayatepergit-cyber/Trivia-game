#pragma once

#include "IDatabase.h"
#include "LoginManager.h"
#include "RoomManager.h"
#include "StatisticsManager.h"
#include "GameManager.h"
#include "LoggedUser.h"

class RoomAdminRequestHandler;
class RoomMemberRequestHandler;
class LoginRequestHandler;
class MenuRequestHandler;
class GameRequestHandler;

class RequestHandlerFactory
{
public:
    RequestHandlerFactory(IDatabase* database);
    ~RequestHandlerFactory();

    LoginRequestHandler* createLoginRequestHandler();
    MenuRequestHandler* createMenuRequestHandler(LoggedUser user);

    RoomAdminRequestHandler* createRoomAdminRequestHandler(LoggedUser user, Room& room);
    RoomMemberRequestHandler* creaeteRoomMemberRequestHandler(LoggedUser user, Room& room);

    GameRequestHandler* createGameRequestHandler(LoggedUser user, unsigned int gameId);

    LoginManager& getLoginManager();
    RoomManager& getRoomManager();
    StatisticsManager& getStatisticsManager();
    GameManager& getGameManager();

private:
    LoginManager m_loginManager;
    RoomManager m_roomManager;
    StatisticsManager m_statisticsManager;
    GameManager m_gameManager;
    IDatabase* m_database;

};
