using LotteryApp.Core.Implementation;
using LotteryApp.Core.Interfaces;
using LotteryApp.DataAccess.Interfaces;
using LotteryApp.Models;
using Moq;
using System;
using System.Collections.Generic;
using System.Text;

namespace LotteryApp.UnitTests
{

    public class BaseTestClass
    {
        protected readonly Mock<IDataAccessor<LotteryGameConfiguration>> mockData;
        protected readonly Mock<IPlayerHandler> mockPlayerHandler;
        protected readonly Mock<ITicketHandler> mockTicketHandler;
        protected readonly Mock<IIOWrapper> mockUi;
        protected readonly GameRuleVersion1 strategy;

        public BaseTestClass()
        {
            mockData = new Mock<IDataAccessor<LotteryGameConfiguration>>(MockBehavior.Strict);
            mockPlayerHandler = new Mock<IPlayerHandler>(MockBehavior.Strict);
            mockTicketHandler = new Mock<ITicketHandler>(MockBehavior.Strict);
            mockUi = new Mock<IIOWrapper>(MockBehavior.Strict);
            strategy = new GameRuleVersion1(mockUi.Object, mockData.Object, mockTicketHandler.Object, mockPlayerHandler.Object);
        }
    }
}
