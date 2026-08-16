#pragma once

#include "Communicator.h"
#include "RequestHandlerFactory.h"
#include <map>
#include<iostream>
#include<thread>


class Server
{
public:
	void run();
	Server(IDatabase* database);
	~Server();

private:
	//this function checks if the user writes EXIT on the console and stops the server
	void listenForExit();


	Communicator m_communicator;
	IDatabase* m_database;
	RequestHandlerFactory m_handlerFactory;
};
