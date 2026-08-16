#include "SqliteDatabase.h"
#include <fstream>
#include <iostream>
#include <algorithm>
#include <random>
#include <utility>


SqliteDatabase::SqliteDatabase()
{
    std::string dbFileName = "myDB.sqlite";

    //check if the database file already exists
    std::ifstream fileCheck(dbFileName);
    bool isNewDatabase = !fileCheck.good();
    fileCheck.close();

    //open or create the database file
    int res = sqlite3_open(dbFileName.c_str(), &_db);

    if (res != SQLITE_OK)
    {
        _db = nullptr;
        return;

    }

    //create the users table if it does not exist yet
    std::string sqlStatement = "CREATE TABLE IF NOT EXISTS users ("
        "username TEXT PRIMARY KEY NOT NULL, "
        "password TEXT NOT NULL, "
        "email TEXT NOT NULL);";

    char* errMessage = nullptr;
    res = sqlite3_exec(_db, sqlStatement.c_str(), nullptr, nullptr, &errMessage);

    if (res != SQLITE_OK)
    {
        sqlite3_free(errMessage);

    }

    //create the questions table and download questions if the table is empty
    this->initializeTriviaQuestions();

    //create the statistics table
    this->initializeStatistics();

}

SqliteDatabase::~SqliteDatabase()
{
    //close the connection to release the file lock
    sqlite3_close(_db);

}

bool SqliteDatabase::doesUserExist(const std::string& username) const
{
    sqlite3_stmt* stmt;
    std::string sql = "SELECT * FROM users WHERE username = ?;";

    //prepare the SQL statement to prevent SQL injection
    sqlite3_prepare_v2(_db, sql.c_str(), -1, &stmt, nullptr);

    //bind the username parameter to the first '?'
    sqlite3_bind_text(stmt, 1, username.c_str(), -1, SQLITE_STATIC);

    //if sqlite3_step returns SQLITE_ROW, a record was found
    bool exists = (sqlite3_step(stmt) == SQLITE_ROW);

    sqlite3_finalize(stmt);
    return exists;

}

bool SqliteDatabase::doesPasswordMatch(const std::string& username, const std::string& password) const
{
    sqlite3_stmt* stmt;
    std::string sql = "SELECT * FROM users WHERE username = ? AND password = ?;";

    sqlite3_prepare_v2(_db, sql.c_str(), -1, &stmt, nullptr);

    //bind both parameters
    sqlite3_bind_text(stmt, 1, username.c_str(), -1, SQLITE_STATIC);
    sqlite3_bind_text(stmt, 2, password.c_str(), -1, SQLITE_STATIC);

    bool match = (sqlite3_step(stmt) == SQLITE_ROW);

    sqlite3_finalize(stmt);
    return match;

}

void SqliteDatabase::addNewUser(const std::string& username, const std::string& password, const std::string& email)
{
    sqlite3_stmt* stmt;
    std::string sql = "INSERT INTO users (username, password, email) VALUES (?, ?, ?);";

    sqlite3_prepare_v2(_db, sql.c_str(), -1, &stmt, nullptr);

    //bind all 3 parameters for the new user
    sqlite3_bind_text(stmt, 1, username.c_str(), -1, SQLITE_STATIC);
    sqlite3_bind_text(stmt, 2, password.c_str(), -1, SQLITE_STATIC);
    sqlite3_bind_text(stmt, 3, email.c_str(), -1, SQLITE_STATIC);

    //execute the insertion
    sqlite3_step(stmt);

    sqlite3_finalize(stmt);

}

void SqliteDatabase::initializeTriviaQuestions()
{
    //create the questions table if it does not exist
    std::string createSql =
        "CREATE TABLE IF NOT EXISTS questions ("
        "id INTEGER PRIMARY KEY AUTOINCREMENT, "
        "question TEXT NOT NULL, "
        "correct_answer TEXT NOT NULL, "
        "answer2 TEXT NOT NULL, "
        "answer3 TEXT NOT NULL, "
        "answer4 TEXT NOT NULL);";

    char* errMessage = nullptr;
    sqlite3_exec(_db, createSql.c_str(), nullptr, nullptr, &errMessage);

    if (errMessage != nullptr)
    {
        sqlite3_free(errMessage);

    }

    //check how many questions are already in the table
    sqlite3_stmt* countStmt = nullptr;
    std::string countSql = "SELECT COUNT(*) FROM questions;";

    sqlite3_prepare_v2(_db, countSql.c_str(), -1, &countStmt, nullptr);

    int questionsCount = 0;

    if (sqlite3_step(countStmt) == SQLITE_ROW)
    {
        questionsCount = sqlite3_column_int(countStmt, 0);

    }

    sqlite3_finalize(countStmt);

    //if there are already questions, we do not download them again
    if (questionsCount > 0)
    {
        return;

    }

    //open internet connection
    HINTERNET internetHandle = InternetOpenA(
        "TriviaClient",
        INTERNET_OPEN_TYPE_DIRECT,
        NULL,
        NULL,
        0
    );

    //open the trivia API URL
    HINTERNET urlHandle = InternetOpenUrlA(
        internetHandle,
        QUESTIONS_URL,
        NULL,
        0,
        INTERNET_FLAG_RELOAD,
        0
    );

    //read the API response into a string
    std::string response;
    char readBuffer[4096];
    DWORD bytesRead = 0;

    while (InternetReadFile(urlHandle, readBuffer, sizeof(readBuffer), &bytesRead) && bytesRead != 0)
    {
        response.append(readBuffer, bytesRead);

    }

    //close internet handles
    InternetCloseHandle(urlHandle);
    InternetCloseHandle(internetHandle);

    //parse the JSON response
    json jsonData = json::parse(response);

    //go over all questions from the API
    for (auto& item : jsonData["results"])
    {
        std::string question = item["question"].get<std::string>();
        std::string correctAnswer = item["correct_answer"].get<std::string>();

        std::string answer2 = item["incorrect_answers"][0].get<std::string>();
        std::string answer3 = item["incorrect_answers"][1].get<std::string>();
        std::string answer4 = item["incorrect_answers"][2].get<std::string>();

        //insert one question into the questions table
        std::string insertSql =
            "INSERT INTO questions (question, correct_answer, answer2, answer3, answer4) "
            "VALUES (?, ?, ?, ?, ?);";

        sqlite3_stmt* insertStmt = nullptr;
        sqlite3_prepare_v2(_db, insertSql.c_str(), -1, &insertStmt, nullptr);

        sqlite3_bind_text(insertStmt, 1, question.c_str(), -1, SQLITE_TRANSIENT);
        sqlite3_bind_text(insertStmt, 2, correctAnswer.c_str(), -1, SQLITE_TRANSIENT);
        sqlite3_bind_text(insertStmt, 3, answer2.c_str(), -1, SQLITE_TRANSIENT);
        sqlite3_bind_text(insertStmt, 4, answer3.c_str(), -1, SQLITE_TRANSIENT);
        sqlite3_bind_text(insertStmt, 5, answer4.c_str(), -1, SQLITE_TRANSIENT);

        sqlite3_step(insertStmt);
        sqlite3_finalize(insertStmt);

    }

}

void SqliteDatabase::initializeStatistics()
{
    bool shouldRecreateTable = false;
    bool hasUsernameColumn = false;

    sqlite3_stmt* stmt = nullptr;

    //check the current structure of the statistics table
    std::string checkSql = "PRAGMA table_info(statistics);";
    int res = sqlite3_prepare_v2(_db, checkSql.c_str(), -1, &stmt, nullptr);

    if (res == SQLITE_OK)
    {
        while (sqlite3_step(stmt) == SQLITE_ROW)
        {
            const unsigned char* columnName = sqlite3_column_text(stmt, 1);

            if (columnName != nullptr && std::string(reinterpret_cast<const char*>(columnName)) == "USERNAME")
            {
                hasUsernameColumn = true;

            }

        }

    }

    sqlite3_finalize(stmt);

    //old statistics table used USER_ID, so we recreate only this table
    if (!hasUsernameColumn)
    {
        shouldRecreateTable = true;

    }

    if (shouldRecreateTable)
    {
        char* errMessage = nullptr;

        std::string dropSql = "DROP TABLE IF EXISTS statistics;";
        sqlite3_exec(_db, dropSql.c_str(), nullptr, nullptr, &errMessage);

        if (errMessage != nullptr)
        {
            sqlite3_free(errMessage);

        }

    }

    //create the statistics table by username
    std::string sqlStatistic =
        "CREATE TABLE IF NOT EXISTS statistics ("
        "USERNAME TEXT PRIMARY KEY NOT NULL, "
        "TOTAL_GAMES INTEGER DEFAULT 0, "
        "CORRECT_ANSWERS INTEGER DEFAULT 0, "
        "WRONG_ANSWERS INTEGER DEFAULT 0, "
        "AVERAGE_TIME REAL DEFAULT 0);";

    char* errMessage = nullptr;

    res = sqlite3_exec(
        _db,
        sqlStatistic.c_str(),
        nullptr,
        nullptr,
        &errMessage
    );

    if (res != SQLITE_OK)
    {
        sqlite3_free(errMessage);
        std::cout << "Error creating statistics table" << std::endl;

    }

}

std::vector<Question> SqliteDatabase::getQuestions(int questionsCount)
{
    std::vector<Question> questions;
    sqlite3_stmt* stmt = nullptr;

    std::string sql =
        "SELECT question, correct_answer, answer2, answer3, answer4 "
        "FROM questions "
        "ORDER BY RANDOM() "
        "LIMIT ?;";

    int res = sqlite3_prepare_v2(_db, sql.c_str(), -1, &stmt, nullptr);

    if (res != SQLITE_OK)
    {
        return questions;

    }

    sqlite3_bind_int(stmt, 1, questionsCount);

    std::random_device rd;
    std::mt19937 generator(rd());

    while (sqlite3_step(stmt) == SQLITE_ROW)
    {
        std::string questionText =
            reinterpret_cast<const char*>(sqlite3_column_text(stmt, 0));

        std::string correctAnswer =
            reinterpret_cast<const char*>(sqlite3_column_text(stmt, 1));

        std::string answer2 =
            reinterpret_cast<const char*>(sqlite3_column_text(stmt, 2));

        std::string answer3 =
            reinterpret_cast<const char*>(sqlite3_column_text(stmt, 3));

        std::string answer4 =
            reinterpret_cast<const char*>(sqlite3_column_text(stmt, 4));

        //put all answers in a list to shuffle them
        std::vector<std::pair<std::string, bool>> mixedAnswers;

        mixedAnswers.push_back(std::pair<std::string, bool>(correctAnswer, true));
        mixedAnswers.push_back(std::pair<std::string, bool>(answer2, false));
        mixedAnswers.push_back(std::pair<std::string, bool>(answer3, false));
        mixedAnswers.push_back(std::pair<std::string, bool>(answer4, false));

        //shuffle so the correct answer is not always first
        std::shuffle(mixedAnswers.begin(), mixedAnswers.end(), generator);

        std::vector<std::string> answers;
        unsigned int correctAnswerId = 1;

        for (unsigned int i = 0; i < mixedAnswers.size(); i++)
        {
            answers.push_back(mixedAnswers[i].first);

            if (mixedAnswers[i].second)
            {
                correctAnswerId = i + 1;

            }

        }

        Question question(questionText, answers, correctAnswerId);
        questions.push_back(question);

    }

    sqlite3_finalize(stmt);

    return questions;

}

double SqliteDatabase::getPlayerAverageAnswerTime(const std::string& username)
{
    sqlite3_stmt* stmt = nullptr;

    //get the player's average answer time
    std::string sql =
        "SELECT AVERAGE_TIME "
        "FROM statistics "
        "WHERE USERNAME = ?;";

    int res = sqlite3_prepare_v2(_db, sql.c_str(), -1, &stmt, nullptr);

    if (res != SQLITE_OK)
    {
        return ERROR_VALUE;

    }

    sqlite3_bind_text(stmt, 1, username.c_str(), -1, SQLITE_TRANSIENT);

    double averageTime = 0;

    if (sqlite3_step(stmt) == SQLITE_ROW)
    {
        averageTime = sqlite3_column_double(stmt, 0);

    }

    sqlite3_finalize(stmt);

    return averageTime;

}

int SqliteDatabase::getNumOfCorrectAnswers(const std::string& username)
{
    sqlite3_stmt* stmt = nullptr;

    //get the number of correct answers
    std::string sql =
        "SELECT CORRECT_ANSWERS "
        "FROM statistics "
        "WHERE USERNAME = ?;";

    int res = sqlite3_prepare_v2(_db, sql.c_str(), -1, &stmt, nullptr);

    if (res != SQLITE_OK)
    {
        return ERROR_VALUE;

    }

    sqlite3_bind_text(stmt, 1, username.c_str(), -1, SQLITE_TRANSIENT);

    int correctAnswers = 0;

    if (sqlite3_step(stmt) == SQLITE_ROW)
    {
        correctAnswers = sqlite3_column_int(stmt, 0);

    }

    sqlite3_finalize(stmt);

    return correctAnswers;

}

int SqliteDatabase::getNumOfWrongAnswers(const std::string& username)
{
    sqlite3_stmt* stmt = nullptr;

    //get the number of wrong answers
    std::string sql =
        "SELECT WRONG_ANSWERS "
        "FROM statistics "
        "WHERE USERNAME = ?;";

    int res = sqlite3_prepare_v2(_db, sql.c_str(), -1, &stmt, nullptr);

    if (res != SQLITE_OK)
    {
        return ERROR_VALUE;

    }

    sqlite3_bind_text(stmt, 1, username.c_str(), -1, SQLITE_TRANSIENT);

    int wrongAnswers = 0;

    if (sqlite3_step(stmt) == SQLITE_ROW)
    {
        wrongAnswers = sqlite3_column_int(stmt, 0);

    }

    sqlite3_finalize(stmt);

    return wrongAnswers;

}

int SqliteDatabase::getNumOfTotalAnswers(const std::string& username)
{
    int correct = this->getNumOfCorrectAnswers(username);
    int wrong = this->getNumOfWrongAnswers(username);

    if (correct == ERROR_VALUE || wrong == ERROR_VALUE)
    {
        return ERROR_VALUE;

    }

    return correct + wrong;

}

int SqliteDatabase::getNumOfPlayerGames(const std::string& username)
{
    sqlite3_stmt* stmt = nullptr;

    //get the number of games the player played
    std::string sql =
        "SELECT TOTAL_GAMES "
        "FROM statistics "
        "WHERE USERNAME = ?;";

    int res = sqlite3_prepare_v2(_db, sql.c_str(), -1, &stmt, nullptr);

    if (res != SQLITE_OK)
    {
        return ERROR_VALUE;

    }

    sqlite3_bind_text(stmt, 1, username.c_str(), -1, SQLITE_TRANSIENT);

    int totalGames = 0;

    if (sqlite3_step(stmt) == SQLITE_ROW)
    {
        totalGames = sqlite3_column_int(stmt, 0);

    }

    sqlite3_finalize(stmt);

    return totalGames;

}

std::vector<std::string> SqliteDatabase::getHighScores()
{
    std::vector<std::string> highScores;
    sqlite3_stmt* stmt = nullptr;

    //sort by correct answers first, then by faster average time
    std::string sql =
        "SELECT USERNAME, CORRECT_ANSWERS, AVERAGE_TIME "
        "FROM statistics "
        "ORDER BY CORRECT_ANSWERS DESC, AVERAGE_TIME ASC, USERNAME ASC "
        "LIMIT 5;";

    int res = sqlite3_prepare_v2(_db, sql.c_str(), -1, &stmt, nullptr);

    if (res != SQLITE_OK)
    {
        return highScores;

    }

    while (sqlite3_step(stmt) == SQLITE_ROW)
    {
        std::string username = reinterpret_cast<const char*>(sqlite3_column_text(stmt, 0));
        int correctAnswers = sqlite3_column_int(stmt, 1);
        double averageTime = sqlite3_column_double(stmt, 2);

        //format average time with two digits after the decimal point
        int roundedNumber = (int)(averageTime * 100 + 0.5);
        int wholePart = roundedNumber / 100;
        int decimalPart = roundedNumber % 100;

        std::string averageTimeString = std::to_string(wholePart) + ".";

        if (decimalPart < 10)
        {
            averageTimeString += "0";

        }

        averageTimeString += std::to_string(decimalPart);

        std::string score =
            username +
            " | Correct: " + std::to_string(correctAnswers) +
            " | Avg time: " + averageTimeString;

        highScores.push_back(score);

    }

    sqlite3_finalize(stmt);

    return highScores;

}

void SqliteDatabase::updatePlayerStatistics(const std::string& username, int correctAnswers, int wrongAnswers, double averageAnswerTime)
{
    sqlite3_stmt* stmt = nullptr;

    //make sure the player has a row in the statistics table
    std::string insertSql =
        "INSERT OR IGNORE INTO statistics "
        "(USERNAME, TOTAL_GAMES, CORRECT_ANSWERS, WRONG_ANSWERS, AVERAGE_TIME) "
        "VALUES (?, 0, 0, 0, 0);";

    int res = sqlite3_prepare_v2(_db, insertSql.c_str(), -1, &stmt, nullptr);

    if (res == SQLITE_OK)
    {
        sqlite3_bind_text(stmt, 1, username.c_str(), -1, SQLITE_TRANSIENT);
        sqlite3_step(stmt);

    }

    sqlite3_finalize(stmt);

    //get old statistics to compute the new weighted average time
    int oldCorrectAnswers = this->getNumOfCorrectAnswers(username);
    int oldWrongAnswers = this->getNumOfWrongAnswers(username);
    int oldTotalAnswers = oldCorrectAnswers + oldWrongAnswers;
    double oldAverageTime = this->getPlayerAverageAnswerTime(username);

    int newAnswersCount = correctAnswers + wrongAnswers;
    int newTotalAnswers = oldTotalAnswers + newAnswersCount;

    double newAverageTime = 0;

    if (newTotalAnswers > 0)
    {
        newAverageTime =
            ((oldAverageTime * oldTotalAnswers) + (averageAnswerTime * newAnswersCount)) / newTotalAnswers;

    }

    std::string updateSql =
        "UPDATE statistics "
        "SET TOTAL_GAMES = TOTAL_GAMES + 1, "
        "CORRECT_ANSWERS = CORRECT_ANSWERS + ?, "
        "WRONG_ANSWERS = WRONG_ANSWERS + ?, "
        "AVERAGE_TIME = ? "
        "WHERE USERNAME = ?;";

    stmt = nullptr;
    res = sqlite3_prepare_v2(_db, updateSql.c_str(), -1, &stmt, nullptr);

    if (res != SQLITE_OK)
    {
        return;

    }

    sqlite3_bind_int(stmt, 1, correctAnswers);
    sqlite3_bind_int(stmt, 2, wrongAnswers);
    sqlite3_bind_double(stmt, 3, newAverageTime);
    sqlite3_bind_text(stmt, 4, username.c_str(), -1, SQLITE_TRANSIENT);

    sqlite3_step(stmt);
    sqlite3_finalize(stmt);

}
