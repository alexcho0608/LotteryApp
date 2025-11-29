using System;
using System.Collections.Generic;
using System.Text;

namespace LotteryApp.Core.Interfaces
{
    public interface IIOWrapper
    {
        public string GetInput();
        public void SendOutput(string output);
    }
}
