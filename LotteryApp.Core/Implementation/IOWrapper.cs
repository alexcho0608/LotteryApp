using LotteryApp.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace LotteryApp.Core.Implementation
{
    public class IOWrapper : IIOWrapper
    {
        public string GetInput()
        {
            var input = Console.ReadLine();
            return input;
        }

        public void SendOutput(string input)
        {
            Console.Write(input);
        }
    }
}
