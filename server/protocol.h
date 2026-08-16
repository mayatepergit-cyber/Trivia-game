#pragma once

//request codes from the client 
const unsigned char LOGIN_REQUEST_CODE = 1;
const unsigned char SIGNUP_REQUEST_CODE = 2;
const unsigned char LOGOUT_REQUEST_CODE = 3;
const unsigned char GET_ROOMS_REQUEST_CODE = 4;
const unsigned char GET_PLAYERS_IN_ROOM_REQUEST_CODE = 5;
const unsigned char JOIN_ROOM_REQUEST_CODE = 6;
const unsigned char CREATE_ROOM_REQUEST_CODE = 7;
const unsigned char HIGH_SCORE_REQUEST_CODE = 8;
const unsigned char PERSONAL_STATS_REQUEST_CODE = 9;
const unsigned char CLOSE_ROOM_REQUEST_CODE = 10;
const unsigned char START_GAME_REQUEST_CODE = 11;
const unsigned char GET_ROOM_STATE_REQUEST_CODE = 12;
const unsigned char LEAVE_ROOM_REQUEST_CODE = 13;
const unsigned char LEAVE_GAME_REQUEST_CODE = 14;
const unsigned char SUBMIT_ANSWER_REQUEST_CODE = 15;
const unsigned char GET_QUESTION_REQUEST_CODE = 16;
const unsigned char GET_GAME_RESULTS_REQUEST_CODE = 17;


//response codes from the server 
const unsigned char LOGIN_RESPONSE_CODE = 101;
const unsigned char SIGNUP_RESPONSE_CODE = 102;
const unsigned char ERROR_RESPONSE_CODE = 103;
const unsigned char LOGOUT_RESPONSE_CODE = 104;
const unsigned char GET_ROOMS_RESPONSE_CODE = 105;
const unsigned char GET_PLAYERS_IN_ROOM_RESPONSE_CODE = 106;
const unsigned char JOIN_ROOM_RESPONSE_CODE = 107;
const unsigned char CREATE_ROOM_RESPONSE_CODE = 108;
const unsigned char HIGH_SCORE_RESPONSE_CODE = 109;
const unsigned char PERSONAL_STATS_RESPONSE_CODE = 110;
const unsigned char CLOSE_ROOM_RESPONSE_CODE = 111;
const unsigned char START_GAME_RESPONSE_CODE = 112;
const unsigned char GET_ROOM_STATE_RESPONSE_CODE = 113;
const unsigned char LEAVE_ROOM_RESPONSE_CODE = 114;
const unsigned char GET_GAME_RESULTS_RESPONSE_CODE = 115;
const unsigned char SUBMIT_ANSWER_RESPONSE_CODE = 116;
const unsigned char GET_QUESTION_RESPONSE_CODE = 117;
const unsigned char LEAVE_GAME_RESPONSE_CODE = 118;


const unsigned char VALID = 1;
