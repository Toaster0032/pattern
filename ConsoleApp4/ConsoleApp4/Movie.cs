using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    public class Movie
    {
        public string Name { get; set; }
        public string Genre { get; set; }
        public string Year { get; set; }
        public string Rating { get; set; }
        public string Quality { get; set; }
        public void MoviePrint()
        {
            Console.WriteLine($"{Name} {Genre} {Year} {Rating} {Quality}");
        }
        public override string ToString()
        {
            return $"{Name} {Genre} {Year} {Rating} {Quality}";
        }
    }
}
