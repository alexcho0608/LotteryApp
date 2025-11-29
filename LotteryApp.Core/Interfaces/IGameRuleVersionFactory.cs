using LotteryApp.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace LotteryApp.Core.Interfaces
{
    public interface IGameRuleVersionFactory
    {
        IGameRule GetStrategy(LotteryGameVersionEnum gameRule);
    }
}
