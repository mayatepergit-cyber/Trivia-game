#include "LoggedUser.h"

LoggedUser::LoggedUser(std::string username) : _username(username)
{
}

std::string LoggedUser::getUsername() const
{
    return _username;

}

bool LoggedUser::operator<(const LoggedUser& other) const
{
    return this->_username < other._username;

}
