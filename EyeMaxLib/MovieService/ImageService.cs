using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using EyeMaxLib.MovieLogic.MovieUtils;
using Newtonsoft.Json.Linq;

namespace EyeMaxLib.MovieService
{
    // Note : this code uses a variation of syntax as an alternative to
    // LO3: How to use a webpage API example
    internal class ImageService
    {
        // TMDB API key for authentication
        // note: here we use the apikey not the bearer token
        private const string apikey = "d696b5ed48f526bb95b301d152ca8696";
        // Base URL for TMDB API endpoints
        private const string baseUrl = "https://api.themoviedb.org/3";
        // the base url for thumbnail sized (w92)
        private const string imageBaseUrl = "https://image.tmdb.org/t/p/w92";

        // to be consistent with the LO4 materials, the HttpClient will be instantiated here,
        // rather that in a helper class.
        // you may use the techniques shown in "How to Use a WebApi" if you prefer.
        private static HttpClient client = new HttpClient();

        public async Task<string> GetPosterImageAsync(string title, DateTime dateReleased)
        {
            // Extract the year from dateReleased
            int releaseYear = dateReleased.Year;

            // buld the URL for the API call
            string url = $"{baseUrl}/search/movie?api_key={apikey}&query={title}&include_adult=false&language=en-US&page=1&year={releaseYear}";

            // create the HttpRequest
            var request = new HttpRequestMessage(HttpMethod.Get, url);

            // add a header for the type of data to receive in response
            request.Headers.Add("Accept", "application/json");

            // send the request
            try
            {
                // send the request
                // make the threaded call to the APU
                var response = await client.SendAsync(request);

                // ensure the result is successful, it not, throw error
                response.EnsureSuccessStatusCode();

                //"good" result -- extract the search result from the HttpResponseMessage
                var payload = await response.Content.ReadAsStringAsync();

                // parse the JSON payload (without using the Newsonsoft class mapping)
                // into a JSON object (sytax is similar to Javascript methods)
                //var results = JObject.Parse(payload); // whole payload:object with page property, Results Array property etc
                //var results = JObject.Parse(payload)["page"]; // an int
                var Results = JObject.Parse(payload)["results"]; // an array ( because in TMDB, results is array )

                System.Diagnostics.Debug.WriteLine($"TMDB search for '{title}' (year {releaseYear}): {Results}");

                // if the results array is empty (0 elements = no match for searching)
                // then return the no image path
                if (!Results.HasValues)
                {
                    // no results
                    return "~/Images/no-image.png";
                }

                // Find the result with the closest release year match
                // Holds the TMDB result with the release year closest to our movie's releaseYear
                JToken bestMatch = null;
                // Tracks the smallest difference between TMDB result year and our releaseYear;
                // starts at max to ensure any difference is smaller
                int smallestYearDiff = int.MaxValue;

                // Loop through each movie result returned by TMDB's search
                foreach (var result in Results)
                {
                    // Get the release_date string from the TMDB result (e.g., "1994-06-15")
                    string releaseDate = result["release_date"]?.ToString();

                    // Check if releaseDate exists and can be parsed into a valid DateTime
                    if (!string.IsNullOrEmpty(releaseDate) && DateTime.TryParse(releaseDate, out DateTime tmdbDate))
                    {
                        // Extract the year from the TMDB release_date (e.g., 1994 from "1994-06-15")
                        int tmdbYear = tmdbDate.Year;
                        // Calculate the absolute difference between TMDB's year and our movie's releaseYear
                        // (e.g., |1994 - 1994| = 0)
                        int yearDiff = Math.Abs(tmdbYear - releaseYear);

                        // If this difference is smaller than the current smallest difference, update our best match
                        if (yearDiff < smallestYearDiff)
                        {
                            // Update the smallest difference found so far
                            smallestYearDiff = yearDiff;
                            // Store this TMDB result as the best match so far
                            bestMatch = result;
                        }
                    }
                }
                // If we didn’t find any result with a valid release date,
                // log it and return the default image
                if (bestMatch == null)
                {                    
                    // Return default image if no suitable movie was found
                    return "~/Images/no-image.png";
                }

                // Extract the poster_path from the best match
                var image = bestMatch["poster_path"]?.ToString();

                // Build the full poster URL (or use default image if poster_path is missing)
                string selectedPoster = string.IsNullOrEmpty(image) ? "~/Images/no-image.png" : $"{imageBaseUrl}{image}";               

                // Return the poster URL
                // (e.g., "https://image.tmdb.org/t/p/w92/abc123.jpg" or "~/Images/no-image.png")
                return selectedPoster;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error fetching poster for '{title}' (year {releaseYear}): {ex.Message}");
                return "~/Images/no-image.png";
            }
        }
        // Method to fetch a list of movies from TMDB based on the specified list type
        // searchListType: A string indicating the type of movie list ("now_playing", "popular", "upcoming")
        // Returns a Task<List<TMDBMovie>>, which resolves to a list of TMDBMovie objects
        public async Task<List<TMDBMovie>> GetMovieListAsync(string searchListType)
        {
            // Initialize an empty list to store the movie results
            // TMDBMovie is a custom class with properties like Id, Title, Overview, etc.
            List<TMDBMovie> movies = new List<TMDBMovie>();
            // Declare a variable to hold the TMDB API endpoint path
            // This will be set based on the searchListType (e.g., "movie/now_playing")
            string endpoint;
            // Use a switch statement to map the searchListType to the correct TMDB endpoint
            // This determines which movie list to fetch from the API
            switch (searchListType)
            {
                case "now_playing":
                    endpoint = "movie/now_playing";
                    break;
                case "popular":
                    endpoint = "movie/popular";
                    break;
                case "upcoming":
                    endpoint = "movie/upcoming";
                    break;
                default:
                    endpoint = "movie/now_playing";
                    break;
            }
            // Build the full API URL by combining the base URL, endpoint, API key, and query parameters
            string url = $"{baseUrl}/{endpoint}?api_key={apikey}&language=en-US&page=1";
            // Create a new HTTP GET request for the constructed URL
            // HttpRequestMessage is used to configure the HTTP request
            // HttpMethod.Get specifies that this is a GET request
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            // Add an "Accept" header to the request to specify that we expect JSON data in the response
            // This tells the TMDB API to return the response in JSON format
            request.Headers.Add("Accept", "application/json");

            try
            {
                // Send the HTTP request asynchronously using HttpClient and wait for the response
                // client.SendAsync sends the request and returns a Task<HttpResponseMessage>
                var response = await client.SendAsync(request);
                // Check if the HTTP response status code indicates success (e.g., 200 OK)
                // If the status code is not successful (e.g., 404, 500), this will throw an HttpRequestException
                response.EnsureSuccessStatusCode();
                // Read the response content (JSON data) as a string asynchronously
                // await is used to wait for the content to be read without blocking the thread
                var payload = await response.Content.ReadAsStringAsync();
                // Parse the JSON response string into a JObject (using Newtonsoft.Json)
                // Then extract the "results" array, which contains the list of movies
                // (JArray) casts the "results" property to a JArray for further processing
                var results = (JArray)JObject.Parse(payload)["results"];
                // Convert the JArray of movie objects into a List<TMDBMovie>
                // ToObject<List<TMDBMovie>>() deserializes the JSON array into a list of TMDBMovie objects
                // This maps the JSON properties (e.g., "id", "title") to the TMDBMovie class properties
                movies = results.ToObject<List<TMDBMovie>>();
                // Return the list of movies to the caller
                return movies;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error fetching {searchListType} list:{ex.Message}");
                return new List<TMDBMovie>();
            }
        }
    }
}

