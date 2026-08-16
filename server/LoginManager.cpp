#include "LoginManager.h"
#include <algorithm>
#include <stdexcept>

LoginManager::LoginManager(IDatabase* database) : _database(database)
{
    //make sure the database pointer is valid
    if (_database == nullptr)
    {
        throw std::runtime_error("Database is not initialized");

    }

}

void LoginManager::signup(const std::string& username, const std::string& password, const std::string& email)
{
    //check if the username already exists
    if (_database->doesUserExist(username))
    {
        throw std::runtime_error("User already exists");

    }

    //add the new user to the database
    _database->addNewUser(username, password, email);

}

void LoginManager::login(const std::string& username, const std::string& password)
{
    //check if the user exists in the database
    if (!_database->doesUserExist(username))
    {
        throw std::runtime_error("User does not exist");

    }

    //check if the password matches
    if (!_database->doesPasswordMatch(username, password))
    {
        throw std::runtime_error("Wrong password");

    }

    //do not allow the same user to login twice
    if (isUserLoggedIn(username))
    {
        throw std::runtime_error("User is already logged in");

    }

    //add the user to the logged users list
    _loggedUsers.push_back(LoggedUser(username));

}

void LoginManager::logout(const std::string& username)
{
    //remove the user from the logged users list
    _loggedUsers.erase(
        std::remove_if(_loggedUsers.begin(), _loggedUsers.end(),
            [&](const LoggedUser& user)
            {
                return user.getUsername() == username;

            }),
        _loggedUsers.end()
    );

}

bool LoginManager::isUserLoggedIn(const std::string& username) const
{
    //search the logged users list
    for (const auto& user : _loggedUsers)
    {
        if (user.getUsername() == username)
        {
            return true;

        }

    }

    return false;

}
