using LotteryApp.Core.Interfaces;
using LotteryApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace LotteryApp.Core.Implementation
{
    public class PlayerHandler : IPlayerHandler
    {
        private readonly IIOWrapper IOWrapper;
        private readonly ITicketHandler TicketHandler;
        Random numberGenerator = new Random();
        public PlayerHandler(IIOWrapper ioWrapper, ITicketHandler ticketHandler)
        {
           IOWrapper = ioWrapper;
           TicketHandler = ticketHandler;
        }

        public List<Player> GeneratePlayersAndTickets(LotteryGameConfiguration configuration)
        {
            int player1Tickets;
            while (!int.TryParse(this.IOWrapper.GetInput(), out player1Tickets) || player1Tickets < configuration.MinNumberOfTickets
                || player1Tickets > configuration.MaxNumberOfTickets)
                this.IOWrapper.SendOutput("Invalid input. Enter a number between 1–10: ");
            List<Player> players = new List<Player>();
            players.Add(new Player("Player 1", this.TicketHandler.GenerateConsecutiveTicketNumbersList(1, player1Tickets)));
            var ticketsCounter = player1Tickets;
            // CPU players
            var numberOfCPUPlayers = numberGenerator.Next(configuration.MinNumberOfCPUPlayers, configuration.MaxNumberOfCPUPlayers);
            this.IOWrapper.SendOutput($"Number of CPU players: {numberOfCPUPlayers} ");
            for (int i = 1; i <= numberOfCPUPlayers; i++)
            {
                var numberOfTicketsBought = numberGenerator.Next(configuration.MinNumberOfTickets, configuration.MaxNumberOfTickets);
                var ticketsList = this.TicketHandler.GenerateConsecutiveTicketNumbersList(ticketsCounter, numberOfTicketsBought);
                ticketsCounter += numberOfTicketsBought;
                players.Add(new Player($"Player {i + 1}", ticketsList));
            }
            return players;
        }


        public Dictionary<string, int> GetWinningPlayers(List<Player> players, HashSet<int> winningTicketNumbers)
        {
            var playerToWinningTicketCountMap = new Dictionary<string, int>();
            foreach (var ticket in winningTicketNumbers)
            {
                foreach (var player in players)
                {
                    if (player.Tickets.Contains(ticket))
                    {
                        if (!playerToWinningTicketCountMap.ContainsKey(player.Name))
                            playerToWinningTicketCountMap[player.Name] = 1;
                        else
                            playerToWinningTicketCountMap[player.Name]++;
                        break;
                    }
                }
            }

            return playerToWinningTicketCountMap;
        }
    }
}
