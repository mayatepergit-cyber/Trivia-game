#include "RoomManager.h"
#include <stdexcept>

RoomManager::RoomManager()
{
    //the first room id will be 1
    m_nextRoomId = 1;

}

void RoomManager::createRoom(LoggedUser user, RoomData roomData)
{
    //validate room name
    if (roomData.name.empty())
    {
        throw std::runtime_error("Room name cannot be empty");

    }

    //validate max players
    if (roomData.maxPlayers == 0)
    {
        throw std::runtime_error("Room must have at least one player");

    }

    //validate number of questions
    if (roomData.numOfQuestionsInGame == 0)
    {
        throw std::runtime_error("Room must have at least one question");

    }

    //validate time per question
    if (roomData.timePerQuestion == 0)
    {
        throw std::runtime_error("Time per question must be greater than zero");

    }

    //give the room a new id
    roomData.id = m_nextRoomId;

    //a new room starts in waiting mode
    roomData.status = WAITING;

    //create the room
    Room room(roomData, user);

    //save the room by its id
    m_rooms.insert(std::pair<unsigned int, Room>(roomData.id, room));

    //prepare the next id
    m_nextRoomId++;

}

void RoomManager::deleteRoom(int ID)
{
    //search the room in the map
    std::map<unsigned int, Room>::iterator it = m_rooms.find((unsigned int)ID);

    if (it == m_rooms.end())
    {
        throw std::runtime_error("Room was not found");

    }

    //remove the room from the rooms map
    m_rooms.erase(it);

}

RoomStatus RoomManager::getRoomState(int ID)
{
    Room* room = getRoom(ID);

    if (room == nullptr)
    {
        return CLOSED;

    }

    return room->getStatus();

}

std::vector<RoomData> RoomManager::getRooms()
{
    std::vector<RoomData> roomsData;

    //return only rooms that are not closed
    for (std::map<unsigned int, Room>::iterator it = m_rooms.begin(); it != m_rooms.end(); ++it)
    {
        if (it->second.getStatus() != CLOSED)
        {
            roomsData.push_back(it->second.getRoomData());

        }

    }

    return roomsData;

}

Room* RoomManager::getRoom(int ID)
{
    //search the room in the map
    std::map<unsigned int, Room>::iterator it = m_rooms.find((unsigned int)ID);

    if (it == m_rooms.end())
    {
        return nullptr;

    }

    return &(it->second);

}
