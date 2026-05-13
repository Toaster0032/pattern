using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    public class MovieCatalog
    {
        private IMovieSort<Movie> _sortMovie;
        public void SetSortStrategy(IMovieSort<Movie> sortStrategy) => _sortMovie = sortStrategy;
        public List<Movie> GetSortedProducts(List<Movie> movies)
        {
            if (_sortMovie == null) return movies;
            return _sortMovie.Sort(movies);
        }
    }
}
