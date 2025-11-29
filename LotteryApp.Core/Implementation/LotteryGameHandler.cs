using LotteryApp.Core.Enums;
using LotteryApp.Core.Interfaces;
using LotteryApp.DataAccess.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace LotteryApp.Core.Implementation
{
    public class LotteryGameHandler : ILotteryGameHandler
    {
        private IGameRule strategy;
        private IGameRuleVersionFactory LotteryGameStrategyFactory;

        public LotteryGameHandler(IGameRuleVersionFactory LotteryGameStrategyFactory)
        {
            this.LotteryGameStrategyFactory = LotteryGameStrategyFactory;
        }

        public void RunGame(LotteryGameVersionEnum gameVersion)
        {
            strategy = LotteryGameStrategyFactory.GetStrategy(gameVersion);
            strategy.RunGame();
        }
    }
}
