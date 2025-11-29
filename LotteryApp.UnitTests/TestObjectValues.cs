using LotteryApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace LotteryApp.UnitTests
{
    public static class TestObjectValues
    {
        public static Dictionary<string,int> GameRuleStrategyV1_WinningPlayers_1 = new Dictionary<string, int>
        {
            { "Player 1", 1 }
        };

        public static Dictionary<string, int> GameRuleStrategyV1_WinningPlayers_2 = new Dictionary<string, int>
        {
            { "Player 1", 2 },
            { "Player 2", 1 }
        };

        public static Dictionary<string, int> GameRuleStrategyV1_WinningPlayers_3 = new Dictionary<string, int>
        {
            { "Player 1", 2 },
            { "Player 3", 2 }
        };

        public static List<Player> Players = new List<Player>
        {
            new Player("Player 1", new List<int> { 1, 2, 3 }),
            new Player("Player 2", new List<int> { 4, 5, 6 }),
            new Player("Player 3", new List<int> { 7, 8, 9, 10 })
        };

        public static HashSet<int> WinningTickets_1 = new HashSet<int> { 3 };
        public static HashSet<int> WinningTickets_2 = new HashSet<int> { 3, 6, 9 };
        public static HashSet<int> WinningTickets_3 = new HashSet<int> { 3, 6, 9 };

        public static LotteryGameConfiguration LotteryConfiguration = new LotteryGameConfiguration
            {
                MinNumberOfCPUPlayers = 0,
                MaxNumberOfCPUPlayers = 1,
                MinNumberOfTickets = 1,
                MaxNumberOfTickets = 10,
                AvailableMoneyInDollars = 100,
                PricePerTicketInDollars = 1,
                Prizes = new List<Prize>
                {
                    new Prize { PrizeName = "Grand Prize", PrizeSharePortion = 0.5m },
                    new Prize { PrizeName = "SecondTier", PrizeSharePortion = 0.3m, WinnersPortion = 0.1m },
                    new Prize { PrizeName = "Grand Prize", PrizeSharePortion = 0.1m, WinnersPortion = 0.2m },
                    new Prize { PrizeName = "House", PrizeSharePortion = 0.1m , HouseWinnings = true},
                }
            };
    }
}
