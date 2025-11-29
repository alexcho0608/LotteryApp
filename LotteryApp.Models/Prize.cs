using System;
using System.Collections.Generic;
using System.Text;

namespace LotteryApp.Models
{
    public class Prize
    {
        public string? PrizeName { get; set; }
        public decimal PrizeSharePortion { get; set; }
        public decimal? WinnersPortion { get; set; }
        public bool? HouseWinnings { get; set; }
    }
}
