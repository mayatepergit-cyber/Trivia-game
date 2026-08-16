#include "Question.h"

Question::Question()
{
}

Question::Question(std::string question, std::vector<std::string> answers, unsigned int correctAnswer)
{
    this->m_question = question;
    this->m_possibleAnswers = answers;
    this->correctAnswer = correctAnswer;

}

Question::Question(const Question& other)
{
    this->m_question = other.m_question;
    this->m_possibleAnswers = other.m_possibleAnswers;
    this->correctAnswer = other.correctAnswer;

}

std::string Question::getQuestion() const
{
    return this->m_question;

}

std::vector<std::string> Question::getPossibleAnswers() const
{
    return this->m_possibleAnswers;

}

std::string Question::getCorrectAnswerStr() const
{
    return this->m_possibleAnswers.front();

}

unsigned int Question::getCorrectAnswerID() const
{
    return this->correctAnswer;

}
