using CirkusLunaLibrary.Model;
using CirkusLunaLibrary.RepositoryInterface;

namespace CirkusLunaLibrary.Service
{
    public class BookingService
    {
        // Repository connection
        private readonly IBookingRepository _BookingRepository;
        private readonly IShowRepository _showRepository;

        public BookingService(IBookingRepository bookingRepository, IShowRepository showRepository)
        {
            _BookingRepository = bookingRepository;
            _showRepository = showRepository;
        }

        public bool AddBooking(Booking booking)
        {
            // booking cant be null
            if (booking == null)
            {
                throw new Exception("booking is null, are you sure you're passing it through?");
            }
            
            // getting show from booking._ShowId
            Show show = _showRepository.GetShowById(booking._ShowId);


            // checking if show is in the future
            if (show._DateWithTime < DateTime.Now)
            {
                throw new Exception("Cant book a show in the past!");
            }


            // creating a variable to see how many booked vip seats we have
            int bookedVip = 0;
            int bookedNormal = 0;


            // foreach to calculate how many booked seats we have
            foreach (Seat seat in show._Seats)
            {
                // calculating booked vip seats
                if (seat._IsVip && !seat._IsAvailable)
                {
                    bookedVip = bookedVip + 1;
                }


                // calculating normal vip seats
                if (!seat._IsVip && !seat._IsAvailable)
                {
                    bookedNormal = bookedNormal + 1;
                }
            }


            // if the amount of booked vip seats are equal or more than maxVipSeats, throw an exception
            if (bookedVip >= show._MaxVipSeats)
            {
                throw new Exception("All vip seats are booked!");
            }


            // if the amount of booked normal seats are equal or more than maxNormalSeats, throw an exception
            if (bookedNormal >= show._MaxNormalSeats)
            {
                throw new Exception("All normal seats are booked!");
            }
            else
            {
                return _BookingRepository.AddBooking(booking);
            }
        }


        public Booking GetBookingById(int id)
        {
            if (id == null)
            {
                throw new Exception("Couldn't find booking id, are you sure an id is being passed through?");
            }
            else
            {
                return _BookingRepository.GetBookingById(id);
            }
        }
    }
}