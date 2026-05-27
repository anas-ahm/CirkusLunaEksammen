namespace CirkusLunaLibrary.Model
{
    public class Seat
    {
        // Constructor
        public Seat(int SeatId, int Row, string Number, bool IsVip, bool IsAvailable)
        {
            _SeatId = SeatId;
            _Row = Row;
            _Number = Number;
            _IsVip = IsVip;
            _IsAvailable = IsAvailable;
        }


        // Properties
        public int _SeatId { get; set; }
        public int _Row { get; set; }
        public string _Number { get; set; }
        public bool _IsVip { get; set; }
        public bool _IsAvailable { get; set; }
    
    
        // Constructor for Json to work
        public Seat() { }

    }
}