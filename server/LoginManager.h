#pragma once

#include <vector>
#include <string>
#include "IDatabase.h"
#include "LoggedUser.h"

class LoginManager
{
public:
    LoginManager(IDatabase* database);
    ~LoginManager() = default;

    void signup(const std::string& username, const std::string& password, const std::string& email);
    void login(const std::string& username, const std::string& password);
    void logout(const std::string& username);

private:
    IDatabase* _database;               //pointer to the abstract database
    std::vector<LoggedUser> _loggedUsers; //list of users currently online

    bool isUserLoggedIn(const std::string& username) const;

};
