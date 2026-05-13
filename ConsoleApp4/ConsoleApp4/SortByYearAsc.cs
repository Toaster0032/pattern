using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    public class SortByYearAsc : IMovieSort<Movie>   
    {
        public List<Movie> Sort(List<Movie> movies) => movies.OrderBy(y => y.Year).ToList();
    }
}
