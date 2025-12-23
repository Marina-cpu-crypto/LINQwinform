using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQwinform
{
    public class Ticket
    {
        public string EventName { get; set; }
        public int Price { get; set; }
        public int AvailableTickets { get; set; }
        public EnTicketCategory TicketCategory { get; set; }
        public enum EnTicketCategory
        {
            Standard,
            VIP,
            Student,
            Child,
            Concession,
            Premium,
            Platinum
        }

        public Ticket(string name, int price, int avail, int TicketCategory)
        {
            EventName = name;
            Price = price;
            AvailableTickets = avail;
            this.TicketCategory = (EnTicketCategory)TicketCategory;
        }

        public void Upgrade()
        {
            ++AvailableTickets;
            if ((int)TicketCategory < 6) TicketCategory = (EnTicketCategory)((int)TicketCategory);
        }
        public override string ToString()
        {
            return $"Мероприятие: {EventName} \"Группа\", Цена {Price} руб., Доступно: {AvailableTickets}, Категория: {TicketCategory}";
        }
    }
}
