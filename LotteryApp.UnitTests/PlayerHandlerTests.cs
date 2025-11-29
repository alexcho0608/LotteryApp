using LotteryApp.Core.Implementation;
using LotteryApp.Core.Interfaces;
using LotteryApp.Models;
using Microsoft.VisualStudio.TestPlatform.Utilities;
using Moq;
using System;
using System.Collections.Generic;
using Xunit;

namespace LotteryApp.UnitTests
{
    public class PlayerHandlerTests : BaseTestClass
    {
        [Fact]
        public void GeneratePlayersAndTickets_WithValidInput_NoCpuPlayers_CreatesPlayer1AndReturnsTotal()
        {

            // user enters "3" for tickets
            mockUi.Setup(i => i.GetInput()).Returns("3");
            var outputs = new List<string>();
            mockUi.Setup(i => i.SendOutput(It.IsAny<string>()))
                    .Callback<string>(s => outputs.Add(s));
            // TicketHandler should be asked to generate tickets starting at 1 for 3 tickets
            mockTicketHandler.Setup(t => t.GenerateConsecutiveTicketNumbersList(1, 3))
                      .Returns(new List<int> { 1, 2, 3 });

            var handler = new PlayerHandler(mockUi.Object, mockTicketHandler.Object);

            var config = new LotteryGameConfiguration
            {
                MinNumberOfCPUPlayers = 0,
                MaxNumberOfCPUPlayers = 1,
                MinNumberOfTickets = 1,
                MaxNumberOfTickets = 10
            };

            // Act
            var players = handler.GeneratePlayersAndTickets(config);

            // Assert
            Assert.Contains(outputs, o => o.Contains("Number of CPU players: 0"));
            Assert.Single(players);
            Assert.Equal("Player 1", players[0].Name);
            Assert.Equal(new List<int> { 1, 2, 3 }, players[0].Tickets);
            Assert.Equal(3, players.SelectMany(e => e.Tickets).Count());

            mockUi.Verify(i => i.GetInput(), Times.Once);
            mockTicketHandler.Verify(t => t.GenerateConsecutiveTicketNumbersList(1, 3), Times.Once);
        }

        [Fact]
        public void GeneratePlayersAndTickets_InvalidThenValidInput_PromptsInvalidMessage()
        {
            // Return invalid inputs then a valid one
            mockUi.SetupSequence(i => i.GetInput())
                  .Returns("not-a-number")
                  .Returns("0")   // out of allowed range
                  .Returns("2");  // valid

            var outputs = new List<string>();
            mockUi.Setup(i => i.SendOutput(It.IsAny<string>()))
                  .Callback<string>(s => outputs.Add(s));

            mockTicketHandler.Setup(t => t.GenerateConsecutiveTicketNumbersList(1, 2))
                      .Returns(new List<int> { 1, 2 });

            var handler = new PlayerHandler(mockUi.Object, mockTicketHandler.Object);

            var config = new LotteryGameConfiguration
            {
                MinNumberOfCPUPlayers = 0,
                MaxNumberOfCPUPlayers = 1,
                MinNumberOfTickets = 1,
                MaxNumberOfTickets = 10
            };

            // Act
            var players = handler.GeneratePlayersAndTickets(config);

            // Assert invalid prompt was emitted at least once and result is correct
            Assert.Contains(outputs, o => o.Contains("Invalid input"));
            Assert.Single(players);
            Assert.Equal(2, players.SelectMany(e => e.Tickets).Count());
            mockUi.Verify(i => i.GetInput(), Times.AtLeast(3));
            mockTicketHandler.Verify(t => t.GenerateConsecutiveTicketNumbersList(1, 2), Times.Once);
        }

        [Fact]
        public void GetWinningPlayers_AggregatesWinningCountsPerPlayer()
        {
            var handler = new PlayerHandler(mockUi.Object, mockTicketHandler.Object);

            var players = new List<Player>
            {
                new Player("Player 1", new List<int>{1,2,3}),
                new Player("Player 2", new List<int>{4,5}),
                new Player("Player 3", new List<int>{6})
            };

            // Case A: two winning tickets belong to different players
            var winningNumbersA = new HashSet<int> { 2, 4 };
            var winnersA = handler.GetWinningPlayers(players, winningNumbersA);

            Assert.Equal(2, winnersA.Count);
            Assert.True(winnersA.ContainsKey("Player 1") && winnersA["Player 1"] == 1);
            Assert.True(winnersA.ContainsKey("Player 2") && winnersA["Player 2"] == 1);

            // Case B: multiple winning tickets for the same player
            var winningNumbersB = new HashSet<int> { 1, 2, 3, 6 };
            var winnersB = handler.GetWinningPlayers(players, winningNumbersB);

            Assert.Equal(2, winnersB.Count);
            Assert.True(winnersB.ContainsKey("Player 1") && winnersB["Player 1"] == 3);
            Assert.True(winnersB.ContainsKey("Player 3") && winnersB["Player 3"] == 1);
        }
    }
}