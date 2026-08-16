#include "LoginRequestHandler.h"
#include "RequestHandlerFactory.h"
#include <iostream>
#include <exception>

LoginRequestHandler::LoginRequestHandler(LoginManager& manager, RequestHandlerFactory* factory)
    : m_loginManager(manager), m_handlerFactory(factory)
{
}

LoginRequestHandler::~LoginRequestHandler()
{
}

bool LoginRequestHandler::isRequestRelevant(const RequestInfo& request)
{
    return request.id == LOGIN_REQUEST_CODE || request.id == SIGNUP_REQUEST_CODE;

}

RequestResult LoginRequestHandler::handleRequest(const RequestInfo& request)
{
    RequestResult result;
    result.newHandler = this;

    try
    {
        //check if the request code is valid
        if (!isRequestRelevant(request))
        {
            ErrorResponse errorRes;
            errorRes.message = "Invalid request code";

            result.response = JsonResponsePacketSerializer::serializeResponse(errorRes);
            result.newHandler = nullptr;

            return result;

        }

        if (request.id == LOGIN_REQUEST_CODE)
        {
            //get login data from the request buffer
            LoginRequest loginReq =
                JsonRequestPacketDeserializer::deserializeLoginRequest(request.buffer.data(), request.buffer.size());

            //try to login the user
            m_loginManager.login(loginReq.username, loginReq.password);

            //create success response
            LoginResponse res;
            res.status = 1;

            result.response = JsonResponsePacketSerializer::serializeResponse(res);
            result.newHandler = m_handlerFactory->createMenuRequestHandler(LoggedUser(loginReq.username));

        }
        else if (request.id == SIGNUP_REQUEST_CODE)
        {
            //get signup data from the request buffer
            SignupRequest signupReq =
                JsonRequestPacketDeserializer::deserializeSignupRequest(request.buffer.data(), request.buffer.size());

            //try to create a new user
            m_loginManager.signup(signupReq.username, signupReq.password, signupReq.email);

            //log in the new user right after signup
            m_loginManager.login(signupReq.username, signupReq.password);

            //create success response
            SignupResponse res;
            res.status = 1;

            result.response = JsonResponsePacketSerializer::serializeResponse(res);
            result.newHandler = m_handlerFactory->createMenuRequestHandler(LoggedUser(signupReq.username));

        }

    }
    catch (const nlohmann::json::exception& e)
    {
        std::cout << "Invalid json in request: " << e.what() << std::endl;

        ErrorResponse errorRes;
        errorRes.message = "Invalid json in request";

        result.response = JsonResponsePacketSerializer::serializeResponse(errorRes);
        result.newHandler = nullptr;

    }
    catch (const std::exception& e)
    {
        std::cout << e.what() << std::endl;

        ErrorResponse errorRes;
        errorRes.message = e.what();

        result.response = JsonResponsePacketSerializer::serializeResponse(errorRes);
        result.newHandler = nullptr;

    }

    return result;

}

RequestResult LoginRequestHandler::signup(const RequestInfo& request)
{
    //this function is not used right now
    return RequestResult();

}

RequestResult LoginRequestHandler::login(const RequestInfo& request)
{
    //this function is not used right now
    return RequestResult();

}
