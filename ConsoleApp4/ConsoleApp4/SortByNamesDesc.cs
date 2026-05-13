using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    public class SortByNamesDesc : IMovieSort<Movie>
    {
        public List<Movie> Sort(List<Movie> movies) => movies.OrderByDescending(n => n.Name).ToList();
    }
}
