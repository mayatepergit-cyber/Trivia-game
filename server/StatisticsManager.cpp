#include "StatisticsManager.h"
#include <cmath>

StatisticsManager::StatisticsManager(IDatabase* database)
{
    //save the database pointer
    m_database = database;

}

std::string StatisticsManager::formatDouble(double number)
{
    //keep only two digits after the decimal point
    int roundedNumber = (int)(number * 100 + 0.5);

    int wholePart = roundedNumber / 100;
    int decimalPart = roundedNumber % 100;

    std::string result = std::to_string(wholePart) + ".";

    if (decimalPart < 10)
    {
        result += "0";

    }

    result += std::to_string(decimalPart);

    return result;

}

std::vector<std::string> StatisticsManager::getHighScore()
{
    //return the top 5 players from the database
    return m_database->getHighScores();

}

std::vector<std::string> StatisticsManager::getUserStatistics(const std::string& username)
{
    std::vector<std::string> statistics;

    //get all personal statistics from the database
    int games = m_database->getNumOfPlayerGames(username);
    int correctAnswers = m_database->getNumOfCorrectAnswers(username);
    int totalAnswers = m_database->getNumOfTotalAnswers(username);
    double averageTime = m_database->getPlayerAverageAnswerTime(username);

    //build simple strings for the client
    statistics.push_back("Games: " + std::to_string(games));
    statistics.push_back("Correct answers: " + std::to_string(correctAnswers));
    statistics.push_back("Total answers: " + std::to_string(totalAnswers));
    statistics.push_back("Average answer time: " + formatDouble(averageTime));

    return statistics;

}

void StatisticsManager::saveGameStatistics(const std::vector<PlayerResults>& results)
{
    //save statistics for each player
    for (unsigned int i = 0; i < results.size(); i++)
    {
        m_database->updatePlayerStatistics(
            results[i].username,
            results[i].correctAnswerCount,
            results[i].wrongAnswerCount,
            results[i].averageAnswerTime
        );

    }

}
