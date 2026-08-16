#pragma once

#include <string>
#include <vector>

class Question
{
public:
    Question();
    Question(std::string question, std::vector<std::string> answers, unsigned int correctAnswer);
    Question(const Question& other);

    std::string getQuestion() const;
    std::vector<std::string> getPossibleAnswers() const;
    std::string getCorrectAnswerStr() const;
    unsigned int getCorrectAnswerID() const;

private:
    std::string m_question;
    std::vector<std::string> m_possibleAnswers;
    unsigned int correctAnswer;

};
