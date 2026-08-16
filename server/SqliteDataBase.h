#pragma once

#include <string>
#include <vector>
#include "sqlite3.h"
#include "IDatabase.h"
#include "Question.h"
#include <Windows.h>
#include <WinINet.h>
#include "json.hpp"

#pragma comment(lib, "wininet.lib")

using json = nlohmann::json;

#define QUESTIONS_URL "https://opentdb.com/api.php?amount=10&category=11&difficulty=medium&type=multiple"
#define ERROR_VALUE -1

class SqliteDatabase : public IDatabase
{
public:
    SqliteDatabase();
    virtual ~SqliteDatabase();

    //check if a user exists in the users table
    virtual bool doesUserExist(const std::string& username) const override;

    //check if the password matches the username
    virtual bool doesPasswordMatch(const std::string& username, const std::string& password) const override;

    //add a new user to the database
    virtual void addNewUser(const std::string& username, const std::string& password, const std::string& email) override;

    //create questions table and download questions if empty
    virtual void initializeTriviaQuestions() override;

    //create statistics table
    virtual void initializeStatistics() override;

    //get questions from the database
    virtual std::vector<Question> getQuestions(int questionsCount) override;

    //get average answer time for a player
    virtual double getPlayerAverageAnswerTime(const std::string& username) override;

    //get number of correct answers for a player
    virtual int getNumOfCorrectAnswers(const std::string& username) override;

    //get number of wrong answers for a player
    virtual int getNumOfWrongAnswers(const std::string& username) override;

    //get total number of answers for a player
    virtual int getNumOfTotalAnswers(const std::string& username) override;

    //get number of games for a player
    virtual int getNumOfPlayerGames(const std::string& username) override;

    //get top 5 players
    virtual std::vector<std::string> getHighScores() override;

    //update player statistics after a finished game
    virtual void updatePlayerStatistics(const std::string& username, int correctAnswers, int wrongAnswers, double averageAnswerTime) override;

private:
    sqlite3* _db;

};
