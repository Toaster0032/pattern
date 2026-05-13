using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    public class SortByQualityDesc : IMovieSort<Movie>
    {
        public List<Movie> Sort(List<Movie> movies) => movies.OrderByDescending(q => q.Quality).ToList();
    }
}
