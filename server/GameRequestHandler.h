#pragma once

#include "IRequestHandler.h"
#include "LoggedUser.h"

class GameManager;
class RequestHandlerFactory;

class GameRequestHandler : public IRequestHandler
{
public:
    GameRequestHandler(LoggedUser user, unsigned int gameId, GameManager& gameManager, RequestHandlerFactory& handleFactory);
    ~GameRequestHandler();

    virtual bool isRequestRelevant(const RequestInfo& request) override;
    virtual RequestResult handleRequest(const RequestInfo& request) override;

private:
    LoggedUser m_user;
    unsigned int m_gameId;
    GameManager& m_gameManager;
    RequestHandlerFactory& m_handleFactory;

    RequestResult getQuestion(RequestInfo request);
    RequestResult submitAnswer(RequestInfo request);
    RequestResult leaveGame(RequestInfo request);
    RequestResult getGameResults(RequestInfo request);

};
