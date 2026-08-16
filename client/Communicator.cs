using System;
using System.Net.Sockets;
using System.Windows.Forms;

namespace client
{
    public class Communicator
    {
        const string SERVER_IP = "127.0.0.1";
        const int PORT = 58231;

        private TcpClient? _tcpClient;

        //connect to the server and open the first screen
        public void Start()
        {
            try
            {
                _tcpClient = new TcpClient(SERVER_IP, PORT);

                //run the app
                Application.Run(new startingScreen(this));

            }
            catch (Exception e)
            {
                MessageBox.Show("cant connect to server: " + e.Message);

            }

        }

        //send a packet and get the response
        public byte[] SendAndReceive(byte[] packet)
        {
            NetworkStream stream = _tcpClient.GetStream();

            stream.Write(packet, 0, packet.Length);

            byte[] buffer = new byte[1024];
            int bufferSize = 1024;
            int bytesRead = stream.Read(buffer, 0, bufferSize);

            //copy only the bytes we got
            byte[] response = new byte[bytesRead];
            Array.Copy(buffer, response, bytesRead);

            return response;

        }

        //close the connection
        public void Disconnect()
        {
            if (_tcpClient != null)
            {
                _tcpClient.Close();

            }

        }
    }
}
