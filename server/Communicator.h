#pragma once

#include <WinSock2.h>
#include <Windows.h>
#include <stdio.h>
#include <algorithm>
#include <string>
#include <fstream>
#include <iostream>
#include <vector>
#include <thread>
#include <queue>
#include <condition_variable>
#include <list>
#include <map>
#include "LoginRequestHandler.h"
#include "protocol.h"
#include "json.hpp"

#define SERVER_PORT 58231
#define MAX_MSG_LEN 200

class Communicator
{
private:
    //the key is the socket of the client, the value is the handler for that client
    std::map<SOCKET, IRequestHandler*> m_clients;
    std::mutex m_clientsMutex;

    SOCKET m_serverSocket;
    RequestHandlerFactory& m_handlerFactory;

    void bindAndListen();
    void handleNewClient(SOCKET clientSocket);

public:
    void startHandleRequest();
    Communicator(RequestHandlerFactory& factory);
    ~Communicator();

};
