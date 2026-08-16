#include "GameRequestHandler.h"
#include "GameManager.h"
#include "RequestHandlerFactory.h"
#include "JsonRequestPacketDeserializer.h"
#include "JsonResponsePacketSerializer.h"
#include "protocol.h"
#include "Question.h"
#include "MenuRequestHandler.h"
#include "StatisticsManager.h"

GameRequestHandler::GameRequestHandler(LoggedUser user, unsigned int gameId, GameManager& gameManager, RequestHandlerFactory& handleFactory) :
    m_user(user), m_gameId(gameId), m_gameManager(gameManager), m_handleFactory(handleFactory)
{
}

GameRequestHandler::~GameRequestHandler()
{
}

bool GameRequestHandler::isRequestRelevant(const RequestInfo& request)
{
    return request.id == GET_QUESTION_REQUEST_CODE ||
        request.id == SUBMIT_ANSWER_REQUEST_CODE ||
        request.id == LEAVE_GAME_REQUEST_CODE ||
        request.id == GET_GAME_RESULTS_REQUEST_CODE;

}

RequestResult GameRequestHandler::handleRequest(const RequestInfo& request)
{
    switch (request.id)
    {
    case GET_QUESTION_REQUEST_CODE:
        return getQuestion(request);

    case SUBMIT_ANSWER_REQUEST_CODE:
        return submitAnswer(request);

    case LEAVE_GAME_REQUEST_CODE:
        return leaveGame(request);

    case GET_GAME_RESULTS_REQUEST_CODE:
        return getGameResults(request);

    }

    RequestResult result;

    ErrorResponse errorResponse;
    errorResponse.message = "Invalid game request";

    result.response = JsonResponsePacketSerializer::serializeResponse(errorResponse);
    result.newHandler = this;

    return result;

}

RequestResult GameRequestHandler::getQuestion(RequestInfo request)
{
    RequestResult result;

    try
    {
        //get the current question for this user
        Question question = this->m_gameManager.getQuestionForUser(this->m_gameId, this->m_user);

        GetQuestionResponse response;
        response.status = VALID;
        response.question = question.getQuestion();

        std::vector<std::string> answers = question.getPossibleAnswers();
        unsigned int numAnswers = (unsigned int)answers.size();

        //fill answers map starting from 1
        for (unsigned int i = 0; i < numAnswers; i++)
        {
            response.answers[i + 1] = answers[i];

        }

        result.response = JsonResponsePacketSerializer::serializeResponse(response);
        result.newHandler = this;

    }
    catch (...)
    {
        ErrorResponse errorResponse;
        errorResponse.message = "Get question failed";

        result.response = JsonResponsePacketSerializer::serializeResponse(errorResponse);
        result.newHandler = this;

    }

    return result;

}

RequestResult GameRequestHandler::submitAnswer(RequestInfo request)
{
    RequestResult result;

    try
    {
        SubmitAnswerRequest submitAnswerRequest =
            JsonRequestPacketDeserializer::deserializeSubmitAnswerRequest(request.buffer.data(), (int)request.buffer.size());

        //submit the answer and get the correct answer id back
        unsigned int correctAnswerId =
            this->m_gameManager.submitAnswer(
                this->m_gameId,
                this->m_user,
                submitAnswerRequest.answerID,
                submitAnswerRequest.answerTime
            );

        SubmitAnswerResponse response;
        response.status = VALID;
        response.correctAnswerId = correctAnswerId;

        result.response = JsonResponsePacketSerializer::serializeResponse(response);
        result.newHandler = this;

    }
    catch (...)
    {
        ErrorResponse errorResponse;
        errorResponse.message = "Submit answer failed";

        result.response = JsonResponsePacketSerializer::serializeResponse(errorResponse);
        result.newHandler = this;

    }

    return result;

}

RequestResult GameRequestHandler::leaveGame(RequestInfo request)
{
    RequestResult result;

    //remove the player from the game
    this->m_gameManager.removePlayer(this->m_gameId, this->m_user);

    LeaveGameResponse response;

    response.status = VALID;

    result.response = JsonResponsePacketSerializer::serializeResponse(response);
    result.newHandler = this->m_handleFactory.createMenuRequestHandler(this->m_user);

    return result;

}

RequestResult GameRequestHandler::getGameResults(RequestInfo request)
{
    RequestResult result;

    try
    {
        //do not return results if the game is not finished yet
        if (!this->m_gameManager.isGameFinished(this->m_gameId))
        {
            ErrorResponse errorResponse;
            errorResponse.message = "Game is not finished yet";

            result.response = JsonResponsePacketSerializer::serializeResponse(errorResponse);
            result.newHandler = this;

            return result;

        }

        GetGameResultsResponse response;
        response.status = VALID;
        //get the results from the game manager
        response.results = this->m_gameManager.getGameResults(this->m_gameId);

        //save statistics only once
        if (!this->m_gameManager.areStatisticsSaved(this->m_gameId))
        {
            this->m_handleFactory.getStatisticsManager().saveGameStatistics(response.results);
            this->m_gameManager.markStatisticsAsSaved(this->m_gameId);

        }

        result.response = JsonResponsePacketSerializer::serializeResponse(response);
        result.newHandler = this;

    }
    catch (...)
    {
        ErrorResponse errorResponse;
        errorResponse.message = "Get game results failed";

        result.response = JsonResponsePacketSerializer::serializeResponse(errorResponse);
        result.newHandler = this;

    }

    return result;

}
