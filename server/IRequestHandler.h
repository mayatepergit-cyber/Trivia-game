#pragma once

#include "Requests.h"
#include "responses.h"
#include "protocol.h"
#include "JsonRequestPacketDeserializer.h"
#include "JsonResponsePacketSerializer.h"


class IRequestHandler
{
public:
    IRequestHandler();
    virtual ~IRequestHandler();

    virtual bool isRequestRelevant(const RequestInfo& request) = 0;
    virtual RequestResult handleRequest(const RequestInfo& request) = 0;

};
