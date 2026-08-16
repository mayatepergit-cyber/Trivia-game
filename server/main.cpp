#pragma comment (lib, "ws2_32.lib")

#include "WSAInitializer.h"
#include "Server.h"
#include "SqliteDatabase.h"
#include <iostream>
#include <exception>

#include <vector>
#include <string>

#include "Room.h"
#include "RoomManager.h"
#include "LoggedUser.h"


int main()
{
    try
    {
        WSAInitializer wsaInit;

        //create the database object
        SqliteDatabase* db = new SqliteDatabase();

        //create the server with the database
        Server myServer(db);

        //start the server
        myServer.run();

    }
    catch (std::exception& e)
    {
        std::cout << "Error occured: " << e.what() << std::endl;

    }

    system("PAUSE");
    return 0;

}
