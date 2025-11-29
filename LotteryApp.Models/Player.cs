using System;
using System.Collections.Generic;
using System.Text;

namespace LotteryApp.Models
{
    public class Player
    {
        public string Name { get; set; }
        public List<int> Tickets = new List<int>();
        public Player()
        {
            
        }
        public Player(string name, List<int> tickets)
        {
            Name = name;
            Tickets = tickets;
        }
    }
}
