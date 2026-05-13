using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace ConsoleApp4
{
    class Subscriptions
    {
        public SubState Sub{ get; set; }
        public Subscriptions(SubState free)
        {
            Sub = free;
        }
    }
}
