using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;
using System.Net;

namespace client
{
    public partial class GamePage : Form
    {
        private Communicator _communicator;
        private Serialization _serializer;

        private bool _isAdmin;
        private bool _leaveGameSent = false;
        private bool _answerSubmittedForCurrentQuestion = false;
        private bool _gameFinished = false;

        private uint _questionCount;
        private uint _answerTime;
        private uint _answeredQuestions = 0;
        private uint _correctAnswers = 0;

        private int _timeLeft = 0;

        private string _currentQuestionText = "";

        private System.Windows.Forms.Timer _questionTimer = null!;
        private System.Windows.Forms.Timer _waitingTimer = null!;

        private Dictionary<uint, string> _currentAnswers = new Dictionary<uint, string>();

        private Label titleLabel = null!;
        private Label questionLabel = null!;
        private Label questionsLeftLabel = null!;
        private Label timerLabel = null!;
        private Label correctAnswersLabel = null!;

        private Button answerButton1 = null!;
        private Button answerButton2 = null!;
        private Button answerButton3 = null!;
        private Button answerButton4 = null!;
        private Button leaveGameButton = null!;

        public GamePage(Communicator communicator)
        {
            _communicator = communicator;
            _serializer = new Serialization();
            _isAdmin = false;
            _questionCount = 1;
            _answerTime = 0;

            BuildDesign();
            BuildTimers();

        }

        public GamePage(Communicator communicator, bool isAdmin)
        {
            _communicator = communicator;
            _serializer = new Serialization();
            _isAdmin = isAdmin;
            _questionCount = 1;
            _answerTime = 0;

            BuildDesign();
            BuildTimers();

        }

        public GamePage(Communicator communicator, bool isAdmin, uint questionCount, uint answerTime)
        {
            _communicator = communicator;
            _serializer = new Serialization();
            _isAdmin = isAdmin;
            _questionCount = questionCount;
            _answerTime = answerTime;

            //make sure there is at least 1 question
            if (_questionCount == 0)
            {
                _questionCount = 1;

            }

            BuildDesign();
            BuildTimers();

        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            this.BringToFront();
            this.Activate();

            LoadQuestionFromServer(true);

        }

        private void BuildDesign()
        {
            this.Text = "Trivia - Game";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.AliceBlue;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            titleLabel = new Label();
            titleLabel.Text = "TRIVIA GAME";
            titleLabel.Font = new Font("Perpetua Titling MT", 22, FontStyle.Bold);
            titleLabel.ForeColor = Color.SteelBlue;
            titleLabel.TextAlign = ContentAlignment.MiddleCenter;
            titleLabel.AutoSize = false;
            titleLabel.Location = new Point(0, 25);
            titleLabel.Size = new Size(900, 50);
            this.Controls.Add(titleLabel);

            questionsLeftLabel = new Label();
            questionsLeftLabel.Text = "Questions left: 0";
            questionsLeftLabel.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            questionsLeftLabel.ForeColor = Color.MidnightBlue;
            questionsLeftLabel.TextAlign = ContentAlignment.MiddleCenter;
            questionsLeftLabel.AutoSize = false;
            questionsLeftLabel.Location = new Point(70, 90);
            questionsLeftLabel.Size = new Size(250, 35);
            this.Controls.Add(questionsLeftLabel);

            correctAnswersLabel = new Label();
            correctAnswersLabel.Text = "Correct answers: 0";
            correctAnswersLabel.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            correctAnswersLabel.ForeColor = Color.MidnightBlue;
            correctAnswersLabel.TextAlign = ContentAlignment.MiddleCenter;
            correctAnswersLabel.AutoSize = false;
            correctAnswersLabel.Location = new Point(325, 90);
            correctAnswersLabel.Size = new Size(250, 35);
            this.Controls.Add(correctAnswersLabel);

            timerLabel = new Label();
            timerLabel.Text = "Time left: 0";
            timerLabel.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            timerLabel.ForeColor = Color.MidnightBlue;
            timerLabel.TextAlign = ContentAlignment.MiddleCenter;
            timerLabel.AutoSize = false;
            timerLabel.Location = new Point(580, 90);
            timerLabel.Size = new Size(250, 35);
            this.Controls.Add(timerLabel);

            questionLabel = new Label();
            questionLabel.Text = "Loading question...";
            questionLabel.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            questionLabel.ForeColor = Color.MidnightBlue;
            questionLabel.TextAlign = ContentAlignment.MiddleCenter;
            questionLabel.AutoSize = false;
            questionLabel.Location = new Point(120, 145);
            questionLabel.Size = new Size(660, 105);
            questionLabel.BackColor = Color.Azure;
            questionLabel.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(questionLabel);

            //create the answer buttons
            answerButton1 = CreateAnswerButton("Answer 1", 160, 275);
            answerButton1.Click += answerButton_Click;
            this.Controls.Add(answerButton1);

            answerButton2 = CreateAnswerButton("Answer 2", 490, 275);
            answerButton2.Click += answerButton_Click;
            this.Controls.Add(answerButton2);

            answerButton3 = CreateAnswerButton("Answer 3", 160, 365);
            answerButton3.Click += answerButton_Click;
            this.Controls.Add(answerButton3);

            answerButton4 = CreateAnswerButton("Answer 4", 490, 365);
            answerButton4.Click += answerButton_Click;
            this.Controls.Add(answerButton4);

            leaveGameButton = new Button();
            leaveGameButton.Text = "Leave Game";
            leaveGameButton.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            leaveGameButton.ForeColor = Color.SteelBlue;
            leaveGameButton.FlatStyle = FlatStyle.Flat;
            leaveGameButton.Location = new Point(375, 485);
            leaveGameButton.Size = new Size(150, 42);
            leaveGameButton.Click += leaveGameButton_Click;
            this.Controls.Add(leaveGameButton);

        }

        private Button CreateAnswerButton(string text, int x, int y)
        {
            Button button = new Button();

            button.Text = text;
            button.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            button.ForeColor = Color.SteelBlue;
            button.FlatStyle = FlatStyle.Flat;
            button.Location = new Point(x, y);
            button.Size = new Size(250, 60);

            return button;

        }

        private void BuildTimers()
        {
            //counts down each second
            _questionTimer = new System.Windows.Forms.Timer();
            _questionTimer.Interval = 1000;
            _questionTimer.Tick += questionTimer_Tick;

            //polls for the next question
            _waitingTimer = new System.Windows.Forms.Timer();
            _waitingTimer.Interval = 1000;
            _waitingTimer.Tick += waitingTimer_Tick;

        }

        private void questionTimer_Tick(object? sender, EventArgs e)
        {
            if (_timeLeft > 0)
            {
                _timeLeft--;
                timerLabel.Text = "Time left: " + _timeLeft;

            }

            //time ran out so submit 0
            if (_timeLeft == 0 && !_answerSubmittedForCurrentQuestion && !_gameFinished)
            {
                _questionTimer.Stop();
                SubmitAnswer(0);

            }

        }

        private void waitingTimer_Tick(object? sender, EventArgs e)
        {
            TryLoadNextQuestion();

        }

        private bool LoadQuestionFromServer(bool allowSameQuestion)
        {
            try
            {
                //ask server for a question
                byte[] request = _serializer.SerializeGetQuestionRequest();
                byte[] responseBytes = _communicator.SendAndReceive(request);
                string json = GetJsonFromResponse(responseBytes);

                using (JsonDocument doc = JsonDocument.Parse(json))
                {
                    JsonElement root = doc.RootElement;

                    if (root.TryGetProperty("message", out JsonElement messageElement))
                    {
                        MessageBox.Show(messageElement.GetString() ?? "Failed to get question.");
                        return false;

                    }

                    string questionText = "";

                    if (root.TryGetProperty("question", out JsonElement questionElement))
                    {
                        questionText = WebUtility.HtmlDecode(questionElement.GetString() ?? "");

                    }

                    //same question means we are still waiting
                    if (!allowSameQuestion && questionText == _currentQuestionText)
                    {
                        return false;

                    }

                    _currentQuestionText = questionText;
                    questionLabel.Text = questionText;

                    _currentAnswers.Clear();

                    if (root.TryGetProperty("answers", out JsonElement answersElement))
                    {
                        SetAnswerButton(answerButton1, answersElement, 1);
                        SetAnswerButton(answerButton2, answersElement, 2);
                        SetAnswerButton(answerButton3, answersElement, 3);
                        SetAnswerButton(answerButton4, answersElement, 4);

                    }

                    _answerSubmittedForCurrentQuestion = false;

                    UpdateQuestionsLeftLabel();
                    UpdateCorrectAnswersLabel();
                    StartQuestionTimer();
                    EnableAnswerButtons(true);

                    return true;

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Get question failed: " + ex.Message);
                return false;

            }

        }

        private void TryLoadNextQuestion()
        {
            if (_gameFinished)
            {
                return;

            }

            bool loadedNewQuestion = LoadQuestionFromServer(false);

            if (loadedNewQuestion)
            {
                _waitingTimer.Stop();

            }

        }

        private void SetAnswerButton(Button button, JsonElement answersElement, uint answerId)
        {
            string key = answerId.ToString();

            if (answersElement.ValueKind == JsonValueKind.Object)
            {
                if (answersElement.TryGetProperty(key, out JsonElement answerElement))
                {
                    button.Text = WebUtility.HtmlDecode(answerElement.GetString() ?? "");
                    button.Tag = answerId;
                    _currentAnswers[answerId] = button.Text;
                    return;

                }

            }

            if (answersElement.ValueKind == JsonValueKind.Array)
            {
                int index = (int)answerId - 1;

                if (index >= 0 && index < answersElement.GetArrayLength())
                {
                    JsonElement answerElement = answersElement[index];
                    button.Text = WebUtility.HtmlDecode(answerElement.GetString() ?? "");
                    button.Tag = answerId;
                    _currentAnswers[answerId] = button.Text;
                    return;

                }

            }

            //answer not found
            button.Text = "Answer " + answerId;
            button.Tag = answerId;
            _currentAnswers[answerId] = button.Text;

        }

        private void StartQuestionTimer()
        {
            _questionTimer.Stop();

            _timeLeft = (int)_answerTime;
            timerLabel.Text = "Time left: " + _timeLeft;

            if (_timeLeft > 0)
            {
                _questionTimer.Start();

            }

        }

        private void UpdateQuestionsLeftLabel()
        {
            uint questionsLeft = 0;

            if (_questionCount > _answeredQuestions)
            {
                questionsLeft = _questionCount - _answeredQuestions;

            }

            questionsLeftLabel.Text = "Questions left: " + questionsLeft;

        }

        private void UpdateCorrectAnswersLabel()
        {
            correctAnswersLabel.Text = "Correct answers: " + _correctAnswers;

        }

        private void EnableAnswerButtons(bool enabled)
        {
            answerButton1.Enabled = enabled;
            answerButton2.Enabled = enabled;
            answerButton3.Enabled = enabled;
            answerButton4.Enabled = enabled;

        }

        private void answerButton_Click(object? sender, EventArgs e)
        {
            if (sender == null)
            {
                return;

            }

            Button clickedButton = (Button)sender;

            if (clickedButton.Tag == null)
            {
                return;

            }

            uint answerId = Convert.ToUInt32(clickedButton.Tag);
            SubmitAnswer(answerId);

        }

        private void SubmitAnswer(uint answerId)
        {
            if (_answerSubmittedForCurrentQuestion || _gameFinished)
            {
                return;

            }

            try
            {
                _answerSubmittedForCurrentQuestion = true;

                _questionTimer.Stop();
                EnableAnswerButtons(false);

                //calculate how long the player took
                uint answerTime = 0;

                if (_answerTime > 0)
                {
                    answerTime = _answerTime - (uint)_timeLeft;

                }

                //if time ran out use max time
                if (answerId == 0)
                {
                    answerTime = _answerTime;

                }

                //send the answer to the server
                byte[] request = _serializer.SerializeSubmitAnswerRequest(answerId, answerTime);

                byte[] responseBytes = _communicator.SendAndReceive(request);
                string json = GetJsonFromResponse(responseBytes);

                uint correctAnswerId = 0;

                using (JsonDocument doc = JsonDocument.Parse(json))
                {
                    JsonElement root = doc.RootElement;

                    if (root.TryGetProperty("message", out JsonElement messageElement))
                    {
                        MessageBox.Show(messageElement.GetString() ?? "Submit answer failed.");
                        _answerSubmittedForCurrentQuestion = false;
                        EnableAnswerButtons(true);
                        return;

                    }

                    if (root.TryGetProperty("correctAnswerId", out JsonElement correctAnswerElement))
                    {
                        correctAnswerId = correctAnswerElement.GetUInt32();

                    }

                }

                if (answerId == 0)
                {
                    //time ran out show the correct answer
                    string correctAnswerText = GetAnswerTextById(correctAnswerId);
                    MessageBox.Show("Time is up. Correct answer is: " + correctAnswerText);

                }
                else if (answerId == correctAnswerId)
                {
                    _correctAnswers++;
                    UpdateCorrectAnswersLabel();
                    MessageBox.Show("Correct answer!");

                }
                else
                {
                    //wrong answer show the correct one
                    string correctAnswerText = GetAnswerTextById(correctAnswerId);
                    MessageBox.Show("Wrong answer. Correct answer is: " + correctAnswerText);

                }

                _answeredQuestions++;
                UpdateQuestionsLeftLabel();

                if (_answeredQuestions >= _questionCount)
                {
                    //all questions done go to results
                    _gameFinished = true;
                    _waitingTimer.Stop();
                    _questionTimer.Stop();

                    OpenResultsPage();
                    return;

                }

                StartWaitingForNextQuestion();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Submit answer failed: " + ex.Message);
                _answerSubmittedForCurrentQuestion = false;
                EnableAnswerButtons(true);

            }

        }

        private void StartWaitingForNextQuestion()
        {
            questionLabel.Text = "Waiting for other players...";
            timerLabel.Text = "Waiting...";
            EnableAnswerButtons(false);

            _waitingTimer.Stop();
            _waitingTimer.Start();

            TryLoadNextQuestion();

        }

        private string GetAnswerTextById(uint answerId)
        {
            if (_currentAnswers.ContainsKey(answerId))
            {
                return _currentAnswers[answerId];

            }

            return answerId.ToString();

        }

        private void OpenResultsPage()
        {
            GameResultsPage resultsPage = new GameResultsPage(_communicator);

            resultsPage.FormClosed += (s, e) =>
            {
                _leaveGameSent = true;
                this.Close();

            };

            resultsPage.Show();
            this.Hide();

        }

        private void leaveGameButton_Click(object? sender, EventArgs e)
        {
            LeaveGameFromServer();
            this.Close();

        }

        private void LeaveGameFromServer()
        {
            if (_leaveGameSent)
            {
                return;

            }

            _leaveGameSent = true;

            try
            {
                //send leave game request
                byte[] request = _serializer.SerializeLeaveGameRequest();
                byte[] responseBytes = _communicator.SendAndReceive(request);

            }
            catch (Exception ex)
            {
                MessageBox.Show("Leave game failed: " + ex.Message);

            }

        }

        //get the json from the response
        private string GetJsonFromResponse(byte[] data)
        {
            if (data == null || data.Length <= 5)
            {
                return "{}";

            }

            return Encoding.UTF8.GetString(data, 5, data.Length - 5);

        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_questionTimer != null)
            {
                _questionTimer.Stop();

            }

            if (_waitingTimer != null)
            {
                _waitingTimer.Stop();

            }

            LeaveGameFromServer();

            base.OnFormClosing(e);

        }
    }
}
