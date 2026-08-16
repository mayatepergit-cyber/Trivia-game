#pragma once

#include <string>
#include <vector>
#include "LoggedUser.h"

enum RoomStatus
{
    WAITING = 0,
    PLAYING = 1,
    CLOSED = 2
};

struct RoomData
{
    unsigned int id;
    std::string name;
    unsigned int maxPlayers;
    unsigned int numOfQuestionsInGame;
    unsigned int timePerQuestion;
    RoomStatus status;
};

class Room
{
public:
    Room(RoomData metadata, LoggedUser user);

    void addUser(LoggedUser user);
    void removeUser(LoggedUser user);
    std::vector<std::string> getAllUsers();

    RoomData getRoomData() const;
    unsigned int getId() const;
    RoomStatus getStatus() const;
    void setRoomData(RoomData data);

private:
    RoomData m_metadata;
    std::vector<LoggedUser> m_users;

};
