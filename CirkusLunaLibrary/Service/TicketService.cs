using CirkusLunaLibrary.Model;

namespace CirkusLunaLibrary.Service
{
    public class TicketService
    {
        private readonly TicketType normalTicket = new TicketType(1, "NormalTicket", 125);
        private readonly TicketType childTicket = new TicketType(2, "ChildTicket", 65);
        private readonly TicketType vipTicket = new TicketType(3, "VipTicket", 235);

        public TicketType GetTicketById(int id)
        {
            if (id == normalTicket._TicketId)
            {
                return normalTicket;
            }

            if (id == childTicket._TicketId)
            {
                return childTicket;
            }

            if (id == vipTicket._TicketId)
            {
                return vipTicket;
            }
            
            return null;
        }
        
    }
}