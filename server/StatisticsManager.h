#pragma once

#include <string>
#include <vector>
#include "IDatabase.h"
#include "responses.h"

class StatisticsManager
{
public:
    StatisticsManager(IDatabase* database);

    //get top 5 players statistics
    std::vector<std::string> getHighScore();

    //get personal statistics for one user
    std::vector<std::string> getUserStatistics(const std::string& username);

    //save finished game results into the database
    void saveGameStatistics(const std::vector<PlayerResults>& results);

private:
    IDatabase* m_database;

    //format double number with two digits after the decimal point
    std::string formatDouble(double number);

};
