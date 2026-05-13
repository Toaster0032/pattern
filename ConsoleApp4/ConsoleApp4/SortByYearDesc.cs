using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    public class SortByYearDesc : IMovieSort<Movie>
    {
        public List<Movie> Sort(List<Movie> movies) => movies.OrderByDescending(y => y.Year).ToList();
    }
}
