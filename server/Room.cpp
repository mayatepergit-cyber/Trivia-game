#include "Room.h"
#include <stdexcept>

Room::Room(RoomData metadata, LoggedUser user)
{
    //save the room information
    m_metadata = metadata;

    //a new room starts in waiting mode
    m_metadata.status = WAITING;

    //add the room creator as the first user
    m_users.push_back(user);

}

void Room::addUser(LoggedUser user)
{
    //do not add users to a closed room
    if (m_metadata.status == CLOSED)
    {
        throw std::runtime_error("Room is closed");

    }

    //do not add users while the game is already playing
    if (m_metadata.status == PLAYING)
    {
        throw std::runtime_error("Game already started");

    }

    //do not add more users than the room allows
    if (m_users.size() >= m_metadata.maxPlayers)
    {
        throw std::runtime_error("Room is full");

    }

    //do not add the same user twice
    for (unsigned int i = 0; i < m_users.size(); i++)
    {
        if (m_users[i].getUsername() == user.getUsername())
        {
            throw std::runtime_error("User is already in the room");

        }

    }

    //add the user to the room
    m_users.push_back(user);

}

void Room::removeUser(LoggedUser user)
{
    //search for the user in the room
    for (unsigned int i = 0; i < m_users.size(); i++)
    {
        if (m_users[i].getUsername() == user.getUsername())
        {
            //remove the user from the room
            m_users.erase(m_users.begin() + i);

            //if the room is empty, close it
            if (m_users.empty())
            {
                m_metadata.status = CLOSED;

            }

            return;

        }

    }

    throw std::runtime_error("User is not in the room");

}

std::vector<std::string> Room::getAllUsers()
{
    std::vector<std::string> users;

    //convert LoggedUser objects to usernames
    for (unsigned int i = 0; i < m_users.size(); i++)
    {
        users.push_back(m_users[i].getUsername());

    }

    return users;

}

RoomData Room::getRoomData() const
{
    return m_metadata;

}

unsigned int Room::getId() const
{
    return m_metadata.id;

}

RoomStatus Room::getStatus() const
{
    return m_metadata.status;

}

void Room::setRoomData(RoomData data)
{
    this->m_metadata = data;

}
