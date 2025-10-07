using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EyeMaxLib.MovieLogic.MovieUtils
{
    public class Movie
    {
        private int id;
        private string title;
        private string director;
        private string description;
        private DateTime dateReleased;
        private int category;
        bool inTheaters;
        string imageUrl; // NEW in LO4Ex3 - also: make changes to contructor AND MovieDAO.cs

        public Movie() { }

        // For Adding a new movie
        public Movie(int id, string title, string description, string director, DateTime dateReleased, int categoryId, bool inTheater)
        {
            this.Title = title;
            this.Description = description;
            this.Director = director;
            this.DateReleased = dateReleased;
            this.Category = categoryId;
            this.InTheaters = inTheater;
        }

        // For Selecting all Movies
        public Movie(int Id, string Title, string Description,
            string Director, DateTime DateReleased, int CategoryId, bool InTheaters, string imageUrl)
        {
            this.Id = Id;
            this.Title = Title;
            this.Description = Description;
            this.Director = Director;
            this.DateReleased = DateReleased;
            this.Category = CategoryId;
            this.InTheaters = InTheaters;
            this.ImageUrl = imageUrl;
        }


        public int Id { get => id; set => id = value; }
        public string Title { get => title; set => title = value; }
        public string Director { get => director; set => director = value; }
        public string Description { get => description; set => description = value; }
        public DateTime DateReleased { get => dateReleased; set => dateReleased = value; }
        public int Category { get => category; set => category = value; }
        public bool InTheaters { get => inTheaters; set => inTheaters = value; }
        public string ImageUrl { get => imageUrl; set => imageUrl = value; }
    }
}

