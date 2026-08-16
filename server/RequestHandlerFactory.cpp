#include "RequestHandlerFactory.h"
#include "LoginRequestHandler.h"
#include "MenuRequestHandler.h"
#include "RoomAdminRequestHandler.h"
#include "RoomMemberRequestHandler.h"
#include "GameRequestHandler.h"

RequestHandlerFactory::RequestHandlerFactory(IDatabase* database)
    : m_loginManager(database),
    m_statisticsManager(database),
    m_gameManager(database)
{
    this->m_database = database;

}

RequestHandlerFactory::~RequestHandlerFactory()
{
}

LoginRequestHandler* RequestHandlerFactory::createLoginRequestHandler()
{
    return new LoginRequestHandler(m_loginManager, this);

}

MenuRequestHandler* RequestHandlerFactory::createMenuRequestHandler(LoggedUser user)
{
    return new MenuRequestHandler(user, m_roomManager, m_statisticsManager, *this);

}

RoomAdminRequestHandler* RequestHandlerFactory::createRoomAdminRequestHandler(LoggedUser user, Room& room)
{
    return new RoomAdminRequestHandler(user, room, this->getRoomManager(), *this);

}

RoomMemberRequestHandler* RequestHandlerFactory::creaeteRoomMemberRequestHandler(LoggedUser user, Room& room)
{
    return new RoomMemberRequestHandler(user, room, this->getRoomManager(), *this);

}

GameRequestHandler* RequestHandlerFactory::createGameRequestHandler(LoggedUser user, unsigned int gameId)
{
    return new GameRequestHandler(user, gameId, this->getGameManager(), *this);

}

LoginManager& RequestHandlerFactory::getLoginManager()
{
    return m_loginManager;

}

RoomManager& RequestHandlerFactory::getRoomManager()
{
    return m_roomManager;

}

StatisticsManager& RequestHandlerFactory::getStatisticsManager()
{
    return m_statisticsManager;

}

GameManager& RequestHandlerFactory::getGameManager()
{
    return m_gameManager;

}
