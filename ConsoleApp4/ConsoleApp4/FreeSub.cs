using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    class FreeSub : ISubState
    {
        
        public void Handle (Subscriptions subs)
        {
            Console.WriteLine("Вы перешли на бесплатную подписку.");
        }
    }
}
