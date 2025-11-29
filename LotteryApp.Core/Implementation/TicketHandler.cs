using LotteryApp.Core.Interfaces;
using LotteryApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace LotteryApp.Core.Implementation
{
    public class TicketHandler : ITicketHandler
    {
        Random numberGenerator = new Random();
        public List<int> GenerateConsecutiveTicketNumbersList(int startingNumber, int numberOfTickets)
        {
            List<int> numbers = new List<int>();

            for (int i = 0; i < numberOfTickets; i++)
                numbers.Add(startingNumber + i);

            return numbers;
        }

        public HashSet<int> GetWinningTicketNumbers(int numberOfWinners, int totalNumberOfTickets, HashSet<int> forbiddenTickets)
        {
            HashSet<int> winningTicketNumbers = new HashSet<int>();

            while (winningTicketNumbers.Count < numberOfWinners)
            {
                var winningTicket = numberGenerator.Next(1, totalNumberOfTickets);
                if (forbiddenTickets.Contains(winningTicket))
                    continue;
                winningTicketNumbers.Add(winningTicket);
                forbiddenTickets.Add(winningTicket);
            }

            return winningTicketNumbers;
        }
    }
}
