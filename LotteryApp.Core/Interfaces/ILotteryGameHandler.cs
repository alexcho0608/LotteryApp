using LotteryApp.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace LotteryApp.Core.Interfaces
{
    public interface ILotteryGameHandler
    {
        public void RunGame(LotteryGameVersionEnum gameVersion);

    }
}
