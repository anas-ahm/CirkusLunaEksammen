namespace CirkusLunaLibrary.Model
{
    public class Booking
    {
        // Constructor
        public Booking(int BookingId, DateTime BookingDate, int NumberOfTickets, int ShowId, TicketType TicketType,
            Seat Seat, Person Customer)
        {
            _BookingId = BookingId;
            _BookingDate = BookingDate;
            _NumberOfTickets = NumberOfTickets;
            _ShowId = ShowId;
            _TicketType = TicketType;
            _Seat = Seat;
            _Customer = Customer;
        }


        // Properties
        public int _BookingId { get; set; }
        public DateTime _BookingDate { get; set; }
        public int _NumberOfTickets { get; set; }
        public int _ShowId { get; set; }
        public TicketType _TicketType { get; set; }
        public Seat _Seat { get; set; }
        public Person _Customer { get; set; }
    
    
        // Constructor for Json
        public Booking() { }


    }
}