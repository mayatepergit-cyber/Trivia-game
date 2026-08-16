using System;
using System.Text;
using System.Text.Json;

namespace client
{
    class Deserialization
    {
        //read the login response
        public LoginResponse DeserializeLoginResponse(byte[] data)
        {
            //skip the first 5 bytes
            string json = Encoding.UTF8.GetString(data, 5, data.Length - 5);

            using (JsonDocument doc = JsonDocument.Parse(json))
            {
                LoginResponse response = new LoginResponse();

                //check if there is a status
                if (doc.RootElement.TryGetProperty("status", out JsonElement statusElem))
                {
                    response.status = statusElem.GetUInt32();

                }
                else
                {
                    //no status means it failed
                    response.status = 0;

                }

                return response;

            }

        }

        //read the signup response
        public SignupResponse DeserializeSignupResponse(byte[] data)
        {
            //skip the first 5 bytes
            string json = Encoding.UTF8.GetString(data, 5, data.Length - 5);

            using (JsonDocument doc = JsonDocument.Parse(json))
            {
                SignupResponse response = new SignupResponse();

                //check if there is a status
                if (doc.RootElement.TryGetProperty("status", out JsonElement statusElem))
                {
                    response.status = statusElem.GetUInt32();

                }
                else
                {
                    //no status means signup failed
                    response.status = 0;

                }

                return response;

            }

        }

        //get the json from the response
        public string GetJsonFromResponse(byte[] data)
        {
            if (data == null || data.Length <= 5)
            {
                return "Empty response from server";

            }

            return Encoding.UTF8.GetString(data, 5, data.Length - 5);

        }
    }
}
