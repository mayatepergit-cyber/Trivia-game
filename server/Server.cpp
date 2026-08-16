#include "Server.h"
#include <iostream>
#include <thread>
#include <cstdlib>
#include <stdexcept>

Server::Server(IDatabase* database) :
	m_database(database),
	m_handlerFactory(database),
	m_communicator(m_handlerFactory)
{
	// Make sure the database pointer is valid
	if (m_database == nullptr)
	{
		throw std::runtime_error("Database is not initialized");
	}
}

Server::~Server()
{
	// Delete the database object that was created with new
	if (m_database != nullptr)
	{
		delete m_database;
		m_database = nullptr;
	}
}

void Server::run()
{
	// Start the communicator in a different thread
	std::thread communicatorThread(&Communicator::startHandleRequest, &m_communicator);

	// Listen for EXIT command in the main thread
	listenForExit();

	// Wait for the communicator thread to finish
	if (communicatorThread.joinable())
	{
		communicatorThread.join();
	}
}

void Server::listenForExit()
{
	std::string input;

	// Keep checking if the user wrote EXIT
	while (true)
	{
		std::getline(std::cin, input);

		if (input == "EXIT")
		{
			std::cout << "Shutting down server" << std::endl;

			// Stop the program
			std::exit(0);
		}
	}
}