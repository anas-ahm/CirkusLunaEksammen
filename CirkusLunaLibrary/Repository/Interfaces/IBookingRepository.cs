using CirkusLunaLibrary.Model;

namespace CirkusLunaLibrary.RepositoryInterface
{
    public interface IBookingRepository
    {
        bool AddBooking(Booking booking);
        public Booking GetBookingById(int id);
    }
}