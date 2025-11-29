using LotteryApp.Models;

namespace LotteryApp.Core.Interfaces
{
    public interface ITicketHandler
    {
        List<int> GenerateConsecutiveTicketNumbersList(int startingNumber, int numberOfTickets);

        HashSet<int> GetWinningTicketNumbers(int numberOfWinners, int totalNumberOfTickets, HashSet<int> forbiddenTickets);
    }
}
