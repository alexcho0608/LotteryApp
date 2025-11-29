using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Moq;
using Xunit;
using LotteryApp.Core.Implementation;
using LotteryApp.DataAccess.Interfaces;
using LotteryApp.Core.Interfaces;
using LotteryApp.Models;

namespace LotteryApp.UnitTests
{
    public class GameRuleVersion1Tests : BaseTestClass
    {
        //private static string ToJson(LotteryGameConfiguration cfg) => JsonSerializer.Serialize(cfg);
        public GameRuleVersion1Tests()
        {
        }

        [Fact]
        public void ExecuteGame_WithValidInput_ProducesExpectedOutputs()
        {
            // Arrange
            var config = TestObjectValues.LotteryConfiguration;
            mockData.Setup(d => d.GetConfigData()).Returns(config);
            var outputs = new List<string>();
            mockUi.Setup(u => u.GetInput()).Returns("3");
            mockUi.Setup(u => u.SendOutput(It.IsAny<string>()))
                  .Callback<string>(s => outputs.Add(s));
            var players = TestObjectValues.Players;
            var numberOfTickets = players.SelectMany(p => p.Tickets).Count();
            mockPlayerHandler.Setup(u => u.GeneratePlayersAndTickets(It.IsAny<LotteryGameConfiguration>()))
                .Returns(players);
            mockPlayerHandler.SetupSequence(u => u.GetWinningPlayers(It.IsAny<List<Player>>(), It.IsAny<HashSet<int>>()))
                .Returns(TestObjectValues.GameRuleStrategyV1_WinningPlayers_1)
                .Returns(TestObjectValues.GameRuleStrategyV1_WinningPlayers_2)
                .Returns(TestObjectValues.GameRuleStrategyV1_WinningPlayers_3);
            mockTicketHandler.SetupSequence(t => t.GetWinningTicketNumbers(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<HashSet<int>>()))
                .Returns(TestObjectValues.WinningTickets_1)
                .Returns(TestObjectValues.WinningTickets_2)
                .Returns(TestObjectValues.WinningTickets_3);
            // Act
            strategy.RunGame();

            //Assert
            Assert.Contains(outputs, o => o.Contains("Welcome to the Bede Lottery"));
            Assert.Contains(outputs, o => o.Contains("Total Tickets Sold:"));
            Assert.Contains(outputs, o => o.Contains("Total Revenue:"));
            Assert.Contains(outputs, o => o.Contains("Grand Prize"));
            Assert.Contains(outputs, o => o.Contains("Congratulations to the winners"));
            mockData.Verify(d => d.GetConfigData(), Times.Once);
            mockUi.Verify(u => u.GetInput(), Times.Never);
            mockUi.Verify(u => u.SendOutput(It.IsAny<string>()), Times.AtLeast(1));
        }
    }
}