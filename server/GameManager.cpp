#include "GameManager.h"
#include <stdexcept>

GameManager::GameManager(IDatabase* database)
{
    this->m_database = database;

}

Game& GameManager::createGame(Room& room)
{
    unsigned int gameId = room.getRoomData().id;

    //if a game already exists for this room, delete the old one
    if (this->m_games.find(gameId) != this->m_games.end())
    {
        this->m_games.erase(gameId);

    }

    std::vector<Question> questions;

    //get questions from the database
    if (this->m_database != nullptr)
    {
        questions = this->m_database->getQuestions(room.getRoomData().numOfQuestionsInGame);

    }

    Game game(gameId, questions);

    //add all players from the room to the game
    std::vector<std::string> users = room.getAllUsers();

    for (unsigned int i = 0; i < users.size(); i++)
    {
        game.addPlayer(LoggedUser(users[i]));

    }

    this->m_games.insert(std::pair<unsigned int, Game>(gameId, game));

    return this->m_games.find(gameId)->second;

}

void GameManager::deleteGame(unsigned int gameId)
{
    std::map<unsigned int, Game>::iterator it = this->m_games.find(gameId);

    if (it != this->m_games.end())
    {
        this->m_games.erase(it);

    }

}

Game* GameManager::getGame(unsigned int gameId)
{
    std::map<unsigned int, Game>::iterator it = this->m_games.find(gameId);

    if (it == this->m_games.end())
    {
        return nullptr;

    }

    return &(it->second);

}

Question GameManager::getQuestionForUser(unsigned int gameId, const LoggedUser& user)
{
    //look for the game
    Game* game = getGame(gameId);

    if (game == nullptr)
    {
        throw std::runtime_error("Game was not found");

    }

    return game->getQuestionForUser(user);

}

unsigned int GameManager::submitAnswer(unsigned int gameId, const LoggedUser& user, unsigned int answerId, unsigned int answerTime)
{
    Game* game = getGame(gameId);

    if (game == nullptr)
    {
        throw std::runtime_error("Game was not found");

    }

    return game->submitAnswer(user, answerId, answerTime);

}

bool GameManager::isGameFinished(unsigned int gameId)
{
    Game* game = getGame(gameId);

    if (game == nullptr)
    {
        return false;

    }

    return game->isGameFinished();

}

void GameManager::removePlayer(unsigned int gameId, const LoggedUser& user)
{
    Game* game = getGame(gameId);

    if (game == nullptr)
    {
        return;

    }

    game->removeUser(user.getUsername());

}

std::vector<PlayerResults> GameManager::getGameResults(unsigned int gameId)
{
    Game* game = getGame(gameId);

    if (game == nullptr)
    {
        throw std::runtime_error("Game was not found");

    }

    return game->getResults();

}

bool GameManager::areStatisticsSaved(unsigned int gameId)
{
    Game* game = getGame(gameId);

    if (game == nullptr)
    {
        return true;

    }

    return game->areStatisticsSaved();

}

void GameManager::markStatisticsAsSaved(unsigned int gameId)
{
    Game* game = getGame(gameId);

    if (game == nullptr)
    {
        return;

    }

    game->markStatisticsAsSaved();

}
