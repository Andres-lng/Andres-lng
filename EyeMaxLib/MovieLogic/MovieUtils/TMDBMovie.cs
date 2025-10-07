using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EyeMaxLib.MovieLogic.MovieUtils
{
    public class TMDBMovie
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Overview { get; set; }
        public string Poster_Path { get; set; }
        public decimal Vote_Average { get; set; }
        public int Vote_Count { get; set; }

        public TMDBMovie() { }

        public TMDBMovie(int id, string title, string overview, string posterPath, decimal voteAverage, int voteCount)
        {
            Id = id;
            Title = title;
            Overview = overview;
            Poster_Path = posterPath;
            Vote_Average = voteAverage;
            Vote_Count = voteCount;
        }
    }
}
