#include "Game.h"
#include <stdexcept>

Game::Game(const unsigned int gameId, const std::vector<Question>& questions)
{
    this->m_gameId = gameId;
    this->m_questions = questions;
    this->m_currentQuestionIndex = 0;
    this->m_statisticsSaved = false;

}

unsigned int Game::getGameId() const
{
    return this->m_gameId;

}

void Game::addPlayer(const LoggedUser& user)
{
    std::string username = user.getUsername();

    //do not add the same player twice
    if (this->m_players.find(username) != this->m_players.end())
    {
        return;

    }

    this->m_players.insert(std::pair<std::string, GameData>(username, createDefaultGameData()));
    this->m_hasAnsweredCurrentQuestion.insert(std::pair<std::string, bool>(username, false));

}

void Game::removeUser(const std::string& username)
{
    //remove from players map
    std::map<std::string, GameData>::iterator playerIt = this->m_players.find(username);

    if (playerIt != this->m_players.end())
    {
        this->m_players.erase(playerIt);

    }

    //remove from answer tracking map
    std::map<std::string, bool>::iterator answerIt = this->m_hasAnsweredCurrentQuestion.find(username);

    if (answerIt != this->m_hasAnsweredCurrentQuestion.end())
    {
        this->m_hasAnsweredCurrentQuestion.erase(answerIt);

    }

    moveToNextQuestionIfNeeded();

}

Question Game::getQuestionForUser(const LoggedUser& user)
{
    std::string username = user.getUsername();

    if (this->m_players.find(username) == this->m_players.end())
    {
        throw std::runtime_error("Player is not in this game");

    }

    if (this->m_questions.size() == 0)
    {
        throw std::runtime_error("There are no questions in this game");

    }

    //if all questions are done, return the last one
    if (this->m_currentQuestionIndex >= this->m_questions.size())
    {
        return this->m_questions[this->m_questions.size() - 1];

    }

    return this->m_questions[this->m_currentQuestionIndex];

}

unsigned int Game::submitAnswer(const LoggedUser& user, unsigned int answerId, unsigned int answerTime)
{
    std::string username = user.getUsername();

    std::map<std::string, GameData>::iterator playerIt = this->m_players.find(username);

    if (playerIt == this->m_players.end())
    {
        throw std::runtime_error("Player is not in this game");

    }

    if (this->m_questions.size() == 0)
    {
        throw std::runtime_error("There are no questions in this game");

    }

    //game is already done, return the last correct answer
    if (this->m_currentQuestionIndex >= this->m_questions.size())
    {
        return this->m_questions[this->m_questions.size() - 1].getCorrectAnswerID();

    }

    Question currentQuestion = this->m_questions[this->m_currentQuestionIndex];
    unsigned int correctAnswerId = currentQuestion.getCorrectAnswerID();

    //do not count answers submitted more than once
    if (this->m_hasAnsweredCurrentQuestion[username])
    {
        return correctAnswerId;

    }

    if (answerId == correctAnswerId)
    {
        playerIt->second.correctAnswerCount++;

    }
    else
    {
        playerIt->second.wrongAnswerCount++;

    }

    playerIt->second.totalAnswerTime += answerTime;

    unsigned int totalAnswers =
        playerIt->second.correctAnswerCount + playerIt->second.wrongAnswerCount;

    if (totalAnswers > 0)
    {
        playerIt->second.averageAnswerTime =
            (double)playerIt->second.totalAnswerTime / totalAnswers;

    }

    this->m_hasAnsweredCurrentQuestion[username] = true;

    moveToNextQuestionIfNeeded();

    return correctAnswerId;

}

std::vector<PlayerResults> Game::getResults() const
{
    std::vector<PlayerResults> results;

    //collect results for all players
    for (std::map<std::string, GameData>::const_iterator it = this->m_players.begin();
        it != this->m_players.end();
        ++it)
    {
        PlayerResults playerResults;

        playerResults.username = it->first;
        playerResults.correctAnswerCount = it->second.correctAnswerCount;
        playerResults.wrongAnswerCount = it->second.wrongAnswerCount;
        playerResults.averageAnswerTime = it->second.averageAnswerTime;

        results.push_back(playerResults);

    }

    return results;

}

bool Game::hasPlayer(const std::string& username) const
{
    return this->m_players.find(username) != this->m_players.end();

}

GameData Game::createDefaultGameData() const
{
    GameData data;

    data.correctAnswerCount = 0;
    data.wrongAnswerCount = 0;
    data.totalAnswerTime = 0;
    data.averageAnswerTime = 0.0;

    return data;

}

bool Game::didAllPlayersAnswer() const
{
    if (this->m_players.size() == 0)
    {
        return false;

    }

    for (std::map<std::string, bool>::const_iterator it = this->m_hasAnsweredCurrentQuestion.begin();
        it != this->m_hasAnsweredCurrentQuestion.end();
        ++it)
    {
        if (!it->second)
        {
            return false;

        }

    }

    return true;

}

void Game::moveToNextQuestionIfNeeded()
{
    if (!didAllPlayersAnswer())
    {
        return;

    }

    //if this was the last question, do not reset the answers
    //the game should stay marked as finished
    if (this->m_currentQuestionIndex + 1 >= this->m_questions.size())
    {
        return;

    }

    this->m_currentQuestionIndex++;

    //reset the answer tracking for the next question
    for (std::map<std::string, bool>::iterator it = this->m_hasAnsweredCurrentQuestion.begin();
        it != this->m_hasAnsweredCurrentQuestion.end();
        ++it)
    {
        it->second = false;

    }

}

bool Game::isGameFinished() const
{
    if (this->m_questions.size() == 0)
    {
        return true;

    }

    if (this->m_currentQuestionIndex + 1 < this->m_questions.size())
    {
        return false;

    }

    return didAllPlayersAnswer();

}

bool Game::areStatisticsSaved() const
{
    return this->m_statisticsSaved;

}

void Game::markStatisticsAsSaved()
{
    this->m_statisticsSaved = true;

}
