using LotteryApp.Core.Enums;
using LotteryApp.Core.Interfaces;
using LotteryApp.DataAccess.Implementations;
using System;
using System.Collections.Generic;
using System.Text;

namespace LotteryApp.Core.Implementation
{
    public class GameRuleVersionFactory : IGameRuleVersionFactory
    {
        private List<IGameRule> gameRuleStrategyItems;
        public GameRuleVersionFactory(List<IGameRule> strategies)
        {
            gameRuleStrategyItems = strategies;
        }
        
        public IGameRule GetStrategy(LotteryGameVersionEnum gameRule)
        {
            return gameRule switch
            {
                LotteryGameVersionEnum.V1 => GetGameRuleStrategy(typeof(GameRuleVersion1)),
                _ => throw new NotImplementedException($"Game rule strategy for {gameRule} is not implemented."),
            };
        }

        private IGameRule GetGameRuleStrategy(Type t)
        {
            var gameStrategy = gameRuleStrategyItems.FirstOrDefault(s => s.GetType() == t) ?? throw new NotImplementedException("Invalid game version");
            return gameStrategy;
        }
    }
}
