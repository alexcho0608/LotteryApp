// See https://aka.ms/new-console-template for more information
using LotteryApp.Core.Implementation;
using LotteryApp.Core.Interfaces;
using LotteryApp.DataAccess.Implementations;
using Microsoft.Extensions.Configuration;

// Build configuration (example: from appsettings.json or environment variables)
var config = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
    .SetBasePath(Directory.GetCurrentDirectory())
    .Build();
var ioWrapper = new IOWrapper();
var ticketHandler = new TicketHandler();
var gameRuleStrategyV1 = new LotteryApp.Core.Implementation.GameRuleVersion1(
    IOWrapper: ioWrapper,
    dataAccessor: new TextFileAccessor(config.GetValue<string>("LOTTERY_CONFIG_FILEPATH") ?? "default.txt"),
    ticketHandler: ticketHandler,
    playerHandler: new LotteryApp.Core.Implementation.PlayerHandler(
        ioWrapper: ioWrapper,
        ticketHandler: ticketHandler
    )
);
var gameRuleFactory = new GameRuleVersionFactory(new List<IGameRule>() { gameRuleStrategyV1 });
new LotteryGameHandler(gameRuleFactory).RunGame(LotteryApp.Core.Enums.LotteryGameVersionEnum.V1);