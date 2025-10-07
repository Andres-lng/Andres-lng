using EyeMaxLib.MovieLogic.MovieUtils;
using EyeMaxLib.MovieData;
using EyeMaxLib.MovieService;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EyeMaxLib.MovieLogic.MovieUtils
{
    public class MovieUtilities
    {
        public List<Movie> SelectAll()
        {
            MovieDAO movieDAO = new MovieDAO();
            return movieDAO.MovieSelectAll();
        }

        public List<Movie> SelectMoviesNowPlaying()
        {
            MovieDAO movieDAO = new MovieDAO();
            return movieDAO.SelectMoviesNowPlaying();
        }

        public void AddMovie(string title, string description, string director, DateTime dateReleased, int categoryId, bool inTheater)
        {
            MovieDAO movieDAO = new MovieDAO();
            Movie newMovie = new Movie(0, title, description, director, dateReleased, categoryId, inTheater);
            movieDAO.InsertMovie(newMovie);
        }

        public void DeleteMovie(int movieID)
        {
            MovieDAO movieDAO = new MovieDAO();
            movieDAO.DeleteMovie(movieID);
        }

        public List<Movie> SelectMoviesByCategory(int categoryId)
        {
            MovieDAO movieDAO = new MovieDAO();
            return movieDAO.SelectMoviesByCategory(categoryId);
        }

        // We need an Asynchronous method that combines local data from SelectMoviesByCategory (int categoryId)
        // with an sync WebAPI call to get the movie poster image url
        public async Task<List<Movie>> SelectMoviesWithPosterByCategoryAsync(int categoryId)
        {
            // get the list of movies from our local database
            List<Movie> movies = SelectMoviesByCategory(categoryId);

            // create an instance of image service
            ImageService service = new ImageService();

            // loop over our movies, look up the poster url and add
            // it to the movie.ImageUrl property
            foreach (Movie movie in movies)
            {
                // call the service layer to the get image url and add it the movie object
                // GetPosterImageAsync returns a Task<string>
                // the await statement, waits for the task to finish and pulls the string out of it
                movie.ImageUrl = await service.GetPosterImageAsync(movie.Title, movie.DateReleased);
            }

            // return the list of movies with image urls
            return movies;
        }

        public async Task<List<TMDBMovie>> GetTMDBMoviesByListAsync(string searchListType)
        {
            ImageService service = new ImageService();
            List<TMDBMovie> movies = await service.GetMovieListAsync(searchListType);
            return movies;
        }
    }
}
