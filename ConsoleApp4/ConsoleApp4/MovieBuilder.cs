using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    class MovieBuilder
    {
        private Movie _movie = new Movie();
        public  MovieBuilder SetName(string name)
        {
            _movie.Name = name;
            return this;
        }
        public MovieBuilder SetGenre(string genre)
        {
            _movie.Genre = genre;
            return this;
        }
        public MovieBuilder SetYear(string year)
        {
            _movie.Year = year;
            return this;
        }
        public MovieBuilder SetRating(string rating)
        {
            _movie.Rating = rating;
            return this;
        }
        public MovieBuilder SetQuality(string quality)
        {
            _movie.Quality = quality;
            return this;
        }
        public Movie Build() => _movie;
    }
}
