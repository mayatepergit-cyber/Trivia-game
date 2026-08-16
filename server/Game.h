#pragma once

#include <string>
#include <map>
#include <vector>
#include "LoggedUser.h"
#include "Question.h"
#include "responses.h"

typedef struct GameData
{
    unsigned int correctAnswerCount;
    unsigned int wrongAnswerCount;
    unsigned int totalAnswerTime;
    double averageAnswerTime;
} GameData;

class Game
{
public:
    Game(const unsigned int gameId, const std::vector<Question>& questions);

    unsigned int getGameId() const;

    void addPlayer(const LoggedUser& user);
    void removeUser(const std::string& username);

    Question getQuestionForUser(const LoggedUser& user);
    unsigned int submitAnswer(const LoggedUser& user, unsigned int answerId, unsigned int answerTime);

    std::vector<PlayerResults> getResults() const;
    bool hasPlayer(const std::string& username) const;
    bool isGameFinished() const;

    bool areStatisticsSaved() const;
    void markStatisticsAsSaved();

private:
    unsigned int m_gameId;
    unsigned int m_currentQuestionIndex;
    bool m_statisticsSaved;

    std::vector<Question> m_questions;
    std::map<std::string, GameData> m_players;
    std::map<std::string, bool> m_hasAnsweredCurrentQuestion;

    GameData createDefaultGameData() const;

    bool didAllPlayersAnswer() const;
    void moveToNextQuestionIfNeeded();

};
