using System;
using Moq;
using Xunit;
using LotteryApp.Core.Implementation;
using LotteryApp.Core.Enums;
using LotteryApp.Core.Interfaces;
using LotteryApp.DataAccess.Interfaces;
using LotteryApp.Models;

namespace LotteryApp.UnitTests
{
    public class GameRuleVersionFactoryTests : BaseTestClass
    {
        public GameRuleVersionFactoryTests()
        {
        }

        [Fact]
        public void GetStrategy_ReturnsRegisteredV1Strategy()
        {
            // Arrange - create a real GameRuleStrategyV1 but inject mocks for its deps
            var factory = new GameRuleVersionFactory(new System.Collections.Generic.List<IGameRule> { strategy });

            // Act
            var resolved = factory.GetStrategy(LotteryGameVersionEnum.V1);

            // Assert
            Assert.Same(strategy, resolved);
        }

        [Fact]
        public void GetStrategy_ThrowsWhenV1NotRegistered()
        {
            // Arrange - factory with empty list
            var factory = new GameRuleVersionFactory(new System.Collections.Generic.List<IGameRule>());

            // Act & Assert - missing V1 should surface the internal NotImplementedException from GetGameRuleStrategy
            var ex = Assert.Throws<NotImplementedException>(() => factory.GetStrategy(LotteryGameVersionEnum.V1));
            Assert.Contains("Invalid game version", ex.Message);
        }

        [Fact]
        public void GetStrategy_ThrowsForUnsupportedEnumValue()
        {
            // Arrange - register nothing, call with unknown enum value
            var factory = new GameRuleVersionFactory(new System.Collections.Generic.List<IGameRule>());

            // craft unsupported enum value (outside defined values)
            var unknown = (LotteryGameVersionEnum.Default);

            // Act & Assert - default switch arm should throw with a message referencing the value
            var ex = Assert.Throws<NotImplementedException>(() => factory.GetStrategy(unknown));
            Assert.Contains($"Game rule strategy for {unknown} is not implemented", ex.Message);
        }
    }
}