using System;
using System.Collections.Generic;
using System.Text;

namespace LotteryApp.Models
{
    public class LotteryGameConfiguration
    {
        public int MaxNumberOfCPUPlayers { get; set; }
        public int MinNumberOfCPUPlayers { get; set; }
        public decimal PricePerTicketInDollars { get; set; }
        public int MinNumberOfTickets { get; set; }
        public int MaxNumberOfTickets { get; set; }
        public int AvailableMoneyInDollars { get; set; }
        public List<Prize>? Prizes { get; set; }
    }
}
