namespace CirkusLunaLibrary.Model
{
    public class TicketType
    {
        // Constructor
        public TicketType(int TicketId, string TicketName, double TicketPrice)
        {
            _TicketId = TicketId;
            _TicketName = TicketName;
            _TicketPrice = TicketPrice;
        }

    
        // Properties
        public int _TicketId { get; set; }
        public string _TicketName { get; set; }
        public double _TicketPrice { get; set; }
    
        // empty constructor for Json
        public TicketType() { }
        
    }
}