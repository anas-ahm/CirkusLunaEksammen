namespace CirkusLunaLibrary.Model
{
    public class Show
    {
        // Constructor
        public Show(int ShowId, DateTime DateWithTime, List<Artist> Artist, List<Seat> Seats, int MaxNormalSeats, int MaxVipSeats, string City, string Address,
            int MaxParking)
        {
            _ShowId = ShowId;
            _DateWithTime = DateWithTime;
            _Artist = Artist;
            _Seats = Seats;
            _MaxNormalSeats = MaxNormalSeats;
            _MaxVipSeats = MaxVipSeats;
            _City = City;
            _Address = Address;
            _MaxParking = MaxParking;
        }

    
        // Properties
        public int _ShowId { get; set; }
        public DateTime _DateWithTime { get; set; }
        public List<Artist> _Artist { get; set; }
        public List<Seat> _Seats { get; set; }
        public int _MaxNormalSeats { get; set; }
        public int _MaxVipSeats { get; set; }

        public string _City { get; set; }
        public string _Address { get; set; }
        public int _MaxParking { get; set; }
        
        // property for getting/calculating the available seat 
        public int _AvailableNormalSeats
        {
            get
            {
                if (_Seats == null) return 0;
                
                int seatCount = 0;
                
                foreach (Seat seat in _Seats)
                {
                    if (seat._IsAvailable && seat._IsVip == false)
                    {
                        seatCount = seatCount + 1;
                    }
                }

                return seatCount;
            }
        }
        
        public int _AvailableVipSeats
        {
            get
            {
                if (_Seats == null) return 0;
                
                int seatCount = 0;
                foreach (Seat seat in _Seats)
                {
                    if (seat._IsAvailable && seat._IsVip)
                    {
                        seatCount = seatCount + 1;
                    }
                }

                return seatCount;
            }
        }

        public void GenerateSeats()
        {
            // create the new list where all seats will be in
            _Seats = new List<Seat>();
            
            // makeing sure that the first seatId is 0 before starting the loops
            int seatId = 0;
            int NormalSeatsPerRow = 20;
            int VipSeatsPerRow = 10;

            for (int i = 1; i <= _MaxVipSeats; i++)
            {
                // Formualr for calculating what row to be on
                // once the loop is 2x bigger than the int row line, the outcome becomes 2 and 3 times bigger is 3 etc..
                int Row = ((i - 1) / VipSeatsPerRow) + 1;
                
                seatId = seatId + 1;
                _Seats.Add(new Seat(seatId, Row, Convert.ToString(seatId), true, true));
            }

            for (int i = 1; i <= _MaxNormalSeats; i++)
            {
                int Row = ((i - 1) / NormalSeatsPerRow) + 1;

                seatId = seatId + 1;
                _Seats.Add(new Seat(seatId, Row, Convert.ToString(seatId), false, true));
            }
        }
        
    
    
        // Constructor for Json to work
        public Show() { }
    }
}

