#pragma once

#include <map>
#include <vector>
#include "Room.h"

class RoomManager
{
public:
    RoomManager();

    void createRoom(LoggedUser user, RoomData roomData);
    void deleteRoom(int ID);
    RoomStatus getRoomState(int ID);
    std::vector<RoomData> getRooms();

    Room* getRoom(int ID);

private:
    std::map<unsigned int, Room> m_rooms;
    unsigned int m_nextRoomId;

};
