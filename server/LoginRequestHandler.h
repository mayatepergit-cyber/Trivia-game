#pragma once

#include "IRequestHandler.h"
#include "Requests.h"
#include "Responses.h"
#include "JsonRequestPacketDeserializer.h"
#include "JsonResponsePacketSerializer.h"
#include "LoginManager.h"
#include "MenuRequestHandler.h"

class RequestHandlerFactory;

class LoginRequestHandler : public IRequestHandler
{
public:
    LoginRequestHandler(LoginManager& manager, RequestHandlerFactory* factory);
    ~LoginRequestHandler();

    //check if the request code is login or signup
    virtual bool isRequestRelevant(const RequestInfo& request) override;

    //handle login or signup request
    virtual RequestResult handleRequest(const RequestInfo& request) override;

private:
    LoginManager& m_loginManager;
    RequestHandlerFactory* m_handlerFactory;

    RequestResult signup(const RequestInfo& request);
    RequestResult login(const RequestInfo& request);

};
