using LotteryApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace LotteryApp.Core.Interfaces
{
    public interface IPlayerHandler
    {
        List<Player> GeneratePlayersAndTickets(LotteryGameConfiguration configuration);

        Dictionary<string, int> GetWinningPlayers(List<Player> players, HashSet<int> winningTicketNumbers);

    }
}
