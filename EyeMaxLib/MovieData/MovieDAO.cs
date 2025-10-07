using EyeMaxLib.MovieData.ConnectionHandler;
using EyeMaxLib.MovieLogic.CateoryUtils;
using EyeMaxLib.MovieLogic.MovieUtils;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EyeMaxLib.MovieData.ConnectionHandler;
using EyeMaxLib.MovieLogic.CateoryUtils;
using EyeMaxLib.MovieLogic.MovieUtils;

namespace EyeMaxLib.MovieData
{
    internal class MovieDAO
    {
        // Selecting All Movies
        public List<Movie> MovieSelectAll()
        {
            List<Movie> movies = new List<Movie>();

            SqlConnection con = new SqlConnection(Connections.ConnectionString());

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "SELECT Id, Title, Description, Director, DateReleased, CategoryId, InTheaters FROM Movies";

            using (con)
            {
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    movies.Add(
                        new Movie(
                            (int)reader["Id"],
                            (string)reader["Title"],
                            (string)reader["Description"],
                            (string)reader["Director"],
                            (DateTime)reader["DateReleased"],
                            (int)reader["CategoryId"],
                            (bool)reader["InTheaters"],
                            "" // New: need an empty ImageUrl property
                        ));
                }
                con.Close();
            }
            return movies;
        }
        // Select Movies Now Playing
        public List<Movie> SelectMoviesNowPlaying()
        {
            List<Movie> movies = new List<Movie>();
            SqlConnection con = new SqlConnection(Connections.ConnectionString());
            SqlCommand cmd = new SqlCommand("SELECT Id, Title, Director, Description, DateReleased, CategoryId, InTheaters FROM Movies WHERE InTheaters = 1", con);

            using (con)
            {
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    movies.Add(new Movie(
                        (int)reader["Id"],
                        (string)reader["Title"],
                        (string)reader["Description"],
                        (string)reader["Director"],
                        (DateTime)reader["DateReleased"],
                        (int)reader["CategoryId"],
                        (bool)reader["InTheaters"],
                        ""
                        ));
                }
                con.Close();
            }
            return movies;
        }

        // Select all Categories
        public List<Category> SelectAllCategories()
        {
            List<Category> categories = new List<Category>();
            SqlConnection con = new SqlConnection(Connections.ConnectionString());
            SqlCommand cmd = new SqlCommand("SELECT CategoryID, Description FROM Categories", con);

            using (con)
            {
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    categories.Add(new Category(
                        (int)reader["CategoryID"],
                        (string)reader["Description"]
                        ));
                }
                con.Close();
            }
            return categories;
        }

        // Add Movie
        public void InsertMovie(Movie movie)
        {
            SqlConnection con = new SqlConnection(Connections.ConnectionString());
            SqlCommand cmd = new SqlCommand(
                "INSERT INTO Movies (Title, Director, Description, DateReleased, CategoryId, InTheaters) " +
                "VALUES (@Title, @Director, @Description, @DateReleased, @CategoryId, @InTheaters)", con);

            cmd.Parameters.AddWithValue("@Title", movie.Title);
            cmd.Parameters.AddWithValue("@Director", movie.Director);
            cmd.Parameters.AddWithValue("@Description", movie.Description);
            cmd.Parameters.AddWithValue("@DateReleased", movie.DateReleased);
            cmd.Parameters.AddWithValue("@CategoryId", movie.Category);
            cmd.Parameters.AddWithValue("@InTheaters", movie.InTheaters);

            using (con)
            {
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }
        }
        // Delete Movie
        public void DeleteMovie(int movieId)
        {
            SqlConnection con = new SqlConnection(Connections.ConnectionString());
            SqlCommand cmd = new SqlCommand("DELETE FROM Movies WHERE Id = @Id", con);

            cmd.Parameters.AddWithValue("@Id", movieId);

            using (con)
            {
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }
        }        

        // Select movies by categories
        public List<Movie> SelectMoviesByCategory(int categoryId)
        {

            List<Movie> movies = new List<Movie>();
            SqlConnection con = new SqlConnection(Connections.ConnectionString());
            SqlCommand cmd = new SqlCommand("SELECT Id, Title, Description, Director, DateReleased, CategoryId, InTheaters FROM Movies WHERE CategoryId = @CategoryId", con);
            cmd.Parameters.AddWithValue("@CategoryId", categoryId);

            using (con)
            {
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    movies.Add(new Movie(
                        (int)reader["Id"],
                        (string)reader["Title"],
                        (string)reader["Description"],
                        (string)reader["Director"],
                        (DateTime)reader["DateReleased"],
                        (int)reader["CategoryId"],
                        (bool)reader["InTheaters"],
                        "" // New for ImageUrl
                        ));
                }
                con.Close();
            }
            return movies;
        }
    }
}


