using System;
using System.Linq;
using Xunit;
using LotteryApp.Core.Implementation;

namespace LotteryApp.UnitTests
{
    public class TicketHandlerTests
    {
        [Fact]
        public void GenerateConsecutiveTicketNumbersList_ReturnsExpectedSequence()
        {
            // Arrange
            var handler = new TicketHandler();
            int start = 10;
            int count = 5;

            // Act
            var result = handler.GenerateConsecutiveTicketNumbersList(start, count);

            // Assert
            Assert.Equal(count, result.Count);
            for (int i = 0; i < count; i++)
            {
                Assert.Equal(start + i, result[i]);
            }
        }

        [Fact]
        public void GenerateConsecutiveTicketNumbersList_ZeroCount_ReturnsEmptyList()
        {
            var handler = new TicketHandler();
            var result = handler.GenerateConsecutiveTicketNumbersList(5, 0);
            Assert.Empty(result);
        }

        [Fact]
        public void GetWinningTicketNumbers_ReturnsRequestedNumberOfUniqueTickets_InValidRange()
        {
            // Arrange
            var handler = new TicketHandler();
            int totalTickets = 100;
            int winnersRequested = 10;

            // Act
            var winners = handler.GetWinningTicketNumbers(winnersRequested, totalTickets, new HashSet<int>());

            // Assert - correct count and uniqueness (HashSet by contract)
            Assert.Equal(winnersRequested, winners.Count);
            Assert.Equal(winnersRequested, winners.Distinct().Count());

            // All winning ticket numbers must be within the range used by the implementation:
            // implementation calls Random.Next(1, totalNumberOfTickets) so valid values are >=1 and < totalNumberOfTickets
            Assert.All(winners, w => Assert.InRange(w, 1, totalTickets - 1));
        }

        [Fact]
        public void GetWinningTicketNumbers_ZeroWinners_ReturnsEmptySet()
        {
            var handler = new TicketHandler();
            var winners = handler.GetWinningTicketNumbers(0, 10, new HashSet<int>() { });
            Assert.Empty(winners);
        }
    }
}