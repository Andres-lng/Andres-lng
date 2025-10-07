using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EyeMaxLib.MovieData.ConnectionHandler
{
    internal class Connections
    {
        private readonly static string conString;

        static Connections()
        {
            conString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\COMP266Movies.mdf;Integrated Security=True";
        }

        public static string ConnectionString()
        {
            return conString;
        }

    }
}
