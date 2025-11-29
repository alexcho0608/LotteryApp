using LotteryApp.Core.Interfaces;
using LotteryApp.DataAccess.Interfaces;
using LotteryApp.Models;
using Microsoft.Extensions.Configuration;
using System.Net.Sockets;
using System.Numerics;
using System.Security.Cryptography;

namespace LotteryApp.Core.Implementation
{
    public class GameRuleVersion1 : IGameRule
    {
        private IIOWrapper IOWrapper;
        private IDataAccessor<LotteryGameConfiguration> DataAccessor;
        private ITicketHandler TicketHandler;
        private IPlayerHandler PlayerHandler;

        public GameRuleVersion1(IIOWrapper IOWrapper, IDataAccessor<LotteryGameConfiguration> dataAccessor, 
            ITicketHandler ticketHandler, IPlayerHandler playerHandler)
        {
            this.IOWrapper = IOWrapper;
            this.DataAccessor = dataAccessor;
            this.TicketHandler = ticketHandler;
            this.PlayerHandler = playerHandler;
        }

        public void RunGame()
        {
            var configuration = this.DataAccessor.GetConfigData();
            this.IOWrapper.SendOutput("Welcome to the Bede Lottery Player 1! \n\n *Your digital balance: $10 \n *Ticket Price: $1.00 each \n How many tickets would YOU like to buy? (1–10): ");

            var players = PlayerHandler.GeneratePlayersAndTickets(configuration);
            var totalNumberOfTickets = players.Sum(p => p.Tickets.Count);
            decimal totalRevenue = totalNumberOfTickets * configuration.PricePerTicketInDollars;

            this.IOWrapper.SendOutput($"\nTotal Tickets Sold: {totalNumberOfTickets}\nTotal Revenue: ${totalRevenue}\n");
            //I wasn't able to understand completely what we should do in the description if number of winners is not divisible by the prize money so I just left the house profit to 0.1 * totalProfit
            // ----- DRAW THE TICKETS FOR EACH PRIZE TIER -----
            var prizeTiers = configuration.Prizes ?? new List<Prize>();
            var forbiddenTickets = new HashSet<int>();
            foreach (var tier in prizeTiers)
            {
                if(tier.HouseWinnings.HasValue && tier.HouseWinnings.Value)
                {
                    decimal houseProfit = totalRevenue * tier.PrizeSharePortion;
                    this.IOWrapper.SendOutput($"House Profit: ${houseProfit}\n");
                    continue;
                }

                decimal prizeAmount = totalRevenue * tier.PrizeSharePortion;
                int numberOfWinningTickets = 1;
                if (tier.WinnersPortion != null)
                {
                   numberOfWinningTickets = (int)Math.Round(totalNumberOfTickets * tier.WinnersPortion.Value);
                }

                decimal winningsPerPerson = Math.Round(prizeAmount / numberOfWinningTickets, 2);
                var winningTickets = this.TicketHandler.GetWinningTicketNumbers(numberOfWinningTickets, totalNumberOfTickets, forbiddenTickets);
                var playerToNumberOfWinningTicketsMap = this.PlayerHandler.GetWinningPlayers(players, winningTickets);
                VisualizeResults(playerToNumberOfWinningTicketsMap, winningsPerPerson, tier.PrizeName);
            }
            this.IOWrapper.SendOutput($"Congratulations to the winners!\n");
        }

        private void VisualizeResults(Dictionary<string, int> playerToNumberOfWinningTicketsMap, decimal winningsPerPerson, string prizeName)
        {
            this.IOWrapper.SendOutput($"{prizeName} : ");
            foreach (var t in playerToNumberOfWinningTicketsMap)
                this.IOWrapper.SendOutput($"{t.Key} ({t.Value}) ");
            if (playerToNumberOfWinningTicketsMap.Count == 1)
            {
                this.IOWrapper.SendOutput($"wins ${winningsPerPerson}");
            }
            else
            {
                this.IOWrapper.SendOutput($"win ${winningsPerPerson} each");
            }
            this.IOWrapper.SendOutput("\n");
        }
    }
}