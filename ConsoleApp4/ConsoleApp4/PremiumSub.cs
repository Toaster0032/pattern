using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    class PremiumSub : ISubState
    {
        public void Handle(Subscriptions subs)
        {
            Console.WriteLine("Вы перешли на премиум подписку.");
        }
    }
}
