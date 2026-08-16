using System;
using System.Windows.Forms;

namespace client
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            //setup the app
            ApplicationConfiguration.Initialize();

            //create communicator and start
            Communicator comm = new Communicator();
            comm.Start();

        }
    }
}
