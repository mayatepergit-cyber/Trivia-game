#pragma once

#include <map>
#include <vector>
#include "Game.h"
#include "Room.h"
#include "IDataBase.h"

class GameManager
{
public:
    GameManager(IDatabase* database);

    Game& createGame(Room& room);
    void deleteGame(unsigned int gameId);

    Game* getGame(unsigned int gameId);

    Question getQuestionForUser(unsigned int gameId, const LoggedUser& user);
    unsigned int submitAnswer(unsigned int gameId, const LoggedUser& user, unsigned int answerId, unsigned int answerTime);
    bool isGameFinished(unsigned int gameId);
    void removePlayer(unsigned int gameId, const LoggedUser& user);

    std::vector<PlayerResults> getGameResults(unsigned int gameId);

    bool areStatisticsSaved(unsigned int gameId);
    void markStatisticsAsSaved(unsigned int gameId);

private:
    std::map<unsigned int, Game> m_games;
    IDatabase* m_database;

};
