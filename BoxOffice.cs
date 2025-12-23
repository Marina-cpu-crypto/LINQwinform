using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static LINQwinform.Ticket;

namespace LINQwinform
{
    public class BoxOffice
    {
        public string Name { get; set; }
        public List<Ticket> tickets { get; set; }

        public BoxOffice(string name/*, List<Ticket> list*/)
        {
            Name = name;
            //tickets = list;
        }
        public void AddTicket(string name, int price, int avail, int TticketCategory)
        {
            tickets.Add(new Ticket(name, price, avail, TticketCategory));
        }
        public new void ToString()
        {
            for (int i = 0; i < tickets.Count; i++) Console.WriteLine(i + 1 + ". " + tickets[i].ToString());
        }
      
    }
}
