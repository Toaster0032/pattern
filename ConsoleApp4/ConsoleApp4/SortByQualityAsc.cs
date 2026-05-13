using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    public class SortByQualityAsc : IMovieSort<Movie>
    {
        public List<Movie> Sort(List<Movie> movies) => movies.OrderBy(q => q.Quality).ToList();
    }
}
