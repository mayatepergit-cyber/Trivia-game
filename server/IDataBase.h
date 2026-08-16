#pragma once

#include <string>
#include <vector>
#include "Question.h"

class IDatabase
{
public:
    virtual ~IDatabase() = default;

    virtual bool doesUserExist(const std::string& username) const = 0;
    virtual bool doesPasswordMatch(const std::string& username, const std::string& password) const = 0;
    virtual void addNewUser(const std::string& username, const std::string& password, const std::string& email) = 0;

    virtual void initializeTriviaQuestions() = 0;
    virtual void initializeStatistics() = 0;

    //get questions from the database
    virtual std::vector<Question> getQuestions(int questionsCount) = 0;

    //get the average answer time of a player
    virtual double getPlayerAverageAnswerTime(const std::string& username) = 0;

    //get the number of correct answers of a player
    virtual int getNumOfCorrectAnswers(const std::string& username) = 0;

    //get the number of wrong answers of a player
    virtual int getNumOfWrongAnswers(const std::string& username) = 0;

    //get the total number of answers of a player
    virtual int getNumOfTotalAnswers(const std::string& username) = 0;

    //get the number of games the player played
    virtual int getNumOfPlayerGames(const std::string& username) = 0;

    //get top 5 players by correct answers and average time
    virtual std::vector<std::string> getHighScores() = 0;

    //update player statistics after a finished game
    virtual void updatePlayerStatistics(const std::string& username, int correctAnswers, int wrongAnswers, double averageAnswerTime) = 0;

};
