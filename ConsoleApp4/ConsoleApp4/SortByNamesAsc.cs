using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    public class SortByNamesAsc : IMovieSort<Movie>
    {
        public List<Movie> Sort(List<Movie> movies) => movies.OrderBy(n => n.Name).ToList();
    }
}
