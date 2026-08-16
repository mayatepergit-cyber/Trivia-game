#include "Communicator.h"
#include "RequestHandlerFactory.h"

Communicator::Communicator(RequestHandlerFactory& factory) : m_handlerFactory(factory)
{
    //this server uses TCP so we use SOCK_STREAM and IPPROTO_TCP
    m_serverSocket = socket(AF_INET, SOCK_STREAM, IPPROTO_TCP);

    if (m_serverSocket == INVALID_SOCKET)
    {
        throw std::exception(__FUNCTION__ " - socket");

    }

}

Communicator::~Communicator()
{
    try
    {
        //lock the clients map before we touch it
        std::lock_guard<std::mutex> lock(m_clientsMutex);

        //go through all clients and close their sockets
        for (auto& pair : m_clients)
        {
            SOCKET clientSocket = pair.first;
            IRequestHandler* handler = pair.second;

            closesocket(clientSocket);
            delete handler;

        }

        //clear the clients map
        m_clients.clear();

        //close the server socket
        closesocket(m_serverSocket);

    }
    catch (...)
    {
    }

}

void Communicator::bindAndListen()
{
    struct sockaddr_in sa = { 0 };

    sa.sin_port = htons(SERVER_PORT); //port that the server listens on
    sa.sin_family = AF_INET;          //IPv4
    sa.sin_addr.s_addr = INADDR_ANY;  //listen on all local addresses

    //bind the socket to the port
    if (bind(m_serverSocket, (struct sockaddr*)&sa, sizeof(sa)) == SOCKET_ERROR)
    {
        throw std::exception(__FUNCTION__ " - bind");

    }

    //start listening for clients
    if (listen(m_serverSocket, SOMAXCONN) == SOCKET_ERROR)
    {
        throw std::exception(__FUNCTION__ " - listen");

    }

    std::cout << "Listening on port " << SERVER_PORT << std::endl;

}

void Communicator::handleNewClient(SOCKET clientSocket)
{
    char codeBuff[1];
    char lengthBuff[4];
    char* dataBuff = nullptr;

    int byteAmount = 0;
    int bytesReceived = 0;
    int dataLength = 0;

    std::cout << "new client connected" << std::endl;

    //create the first handler for this client (login handler)
    IRequestHandler* firstHandler = this->m_handlerFactory.createLoginRequestHandler();

    {
        std::lock_guard<std::mutex> locker(m_clientsMutex);
        this->m_clients.emplace(clientSocket, firstHandler);

    }

    try
    {
        while (true)
        {
            //read the request code (1 byte)
            byteAmount = recv(clientSocket, codeBuff, 1, 0);

            if (byteAmount == 0)
            {
                //client closed the connection
                break;

            }

            if (byteAmount == SOCKET_ERROR)
            {
                //socket error
                break;

            }

            int code = static_cast<int>(static_cast<unsigned char>(codeBuff[0]));

            //read the message length (4 bytes)
            byteAmount = recv(clientSocket, lengthBuff, 4, 0);

            if (byteAmount == 0)
            {
                //client closed the connection
                break;

            }

            if (byteAmount == SOCKET_ERROR)
            {
                //socket error
                break;

            }

            if (byteAmount != 4)
            {
                //we did not get the full length field
                break;

            }

            memcpy(&dataLength, lengthBuff, 4);
            dataLength = ntohl(dataLength);

            if (dataLength <= 0 || dataLength > MAX_MSG_LEN)
            {
                throw std::exception("invalid message length");

            }

            //allocate buffer for the json data
            dataBuff = new char[dataLength];

            bytesReceived = 0;

            //read the full json data
            while (bytesReceived < dataLength)
            {
                byteAmount = recv(clientSocket, dataBuff + bytesReceived, dataLength - bytesReceived, 0);

                if (byteAmount == 0)
                {
                    //client closed the connection
                    break;

                }

                if (byteAmount == SOCKET_ERROR)
                {
                    //socket error
                    break;

                }

                bytesReceived += byteAmount;

            }

            if (bytesReceived != dataLength)
            {
                delete[] dataBuff;
                dataBuff = nullptr;
                break;

            }

            //convert the char buffer to vector
            std::vector<char> dataVector(dataBuff, dataBuff + dataLength);

            delete[] dataBuff;
            dataBuff = nullptr;

            //create request info from what we received
            RequestInfo request = { static_cast<unsigned char>(code), std::time(nullptr), dataVector };

            IRequestHandler* handler = nullptr;

            {
                std::lock_guard<std::mutex> locker(m_clientsMutex);

                auto it = m_clients.find(clientSocket);

                if (it == m_clients.end())
                {
                    break;

                }

                handler = it->second;

                if (handler == nullptr)
                {
                    break;

                }

            }

            if (handler->isRequestRelevant(request))
            {
                RequestResult result = handler->handleRequest(request);

                send(clientSocket, result.response.data(), static_cast<int>(result.response.size()), 0);

                //update the handler if the request changed the state
                if (result.newHandler != nullptr && result.newHandler != handler)
                {
                    std::lock_guard<std::mutex> locker(m_clientsMutex);

                    auto it = m_clients.find(clientSocket);

                    if (it != m_clients.end())
                    {
                        delete it->second;
                        it->second = result.newHandler;

                    }

                }

            }
            else
            {
                ErrorResponse errorRes;
                errorRes.message = "Invalid request type";

                std::vector<char> packet = JsonResponsePacketSerializer::serializeResponse(errorRes);

                send(clientSocket, packet.data(), static_cast<int>(packet.size()), 0);

            }

        }

    }
    catch (const std::exception& e)
    {
        std::cerr << "Exception in clientHandler: " << e.what() << std::endl;

    }

    //free buffer if something failed before delete
    if (dataBuff != nullptr)
    {
        delete[] dataBuff;
        dataBuff = nullptr;

    }

    //remove the client from the map
    {
        std::lock_guard<std::mutex> lock(m_clientsMutex);

        auto it = this->m_clients.find(clientSocket);

        if (it != this->m_clients.end())
        {
            delete it->second;
            this->m_clients.erase(it);

        }

    }

    //close the client socket
    closesocket(clientSocket);

}

void Communicator::startHandleRequest()
{
    this->bindAndListen();

    while (true)
    {
        //wait for a new client to connect
        SOCKET clientSocket = accept(this->m_serverSocket, nullptr, nullptr);

        if (clientSocket == INVALID_SOCKET)
        {
            std::cout << "Error accepting client" << std::endl;

        }
        else
        {
            //handle each client in a separate thread
            std::thread clientThread(&Communicator::handleNewClient, this, clientSocket);
            clientThread.detach();

        }

    }

}
