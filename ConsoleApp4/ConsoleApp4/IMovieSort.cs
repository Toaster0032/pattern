using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    public interface IMovieSort<Movie>
    {
        List<Movie> Sort(List<Movie> movies);
    }
}
