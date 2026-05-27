using System.Text.Json;
using CirkusLunaLibrary.RepositoryInterface;
using CirkusLunaLibrary.Model;


namespace CirkusLunaLibrary.Repository
{
    public class BookingRepository : IBookingRepository
    {
        // saving the json file paths to be used easier 
        private string _FilePathBookings = "Data/Bookings.json";
        
        private int GenerateNewBookingId(List<Booking> bookings)
        {
            if (bookings.Count == 0)
            {
                return 1;
            }

            int maxId = 0;

            foreach (Booking booking in bookings)
            {
                if (booking._BookingId > maxId)
                {
                    maxId = booking._BookingId;
                }
            }
            
            return maxId + 1;
        }
        
        // saves a new object into the json file
        private void SaveBookings(List<Booking> bookings)
        {
            // makes the json file easier to read with writeInteded true
            JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
            
            // Converts admins back into a json string
            string json = JsonSerializer.Serialize(bookings, options);
            
            // Writes the json string into the JSON file.
            // if the json string already exists, it overrides it.
            File.WriteAllText(_FilePathBookings, json); 
        }
        
        // load booking list from json file 
        private List<Booking> LoadAllBookings()
        {
            // if the file doesnt exist, return an empty Booking list
            if (!File.Exists(_FilePathBookings))
            {
                return new List<Booking>();
            }
            
            // reads the json file and returns the data as a string
            string json = File.ReadAllText(_FilePathBookings);
            
            // if the json file is empty, return an empty list
            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<Booking>();
            }

            // Converts all the bookings from a string back into a list.
            List<Booking> bookings = JsonSerializer.Deserialize<List<Booking>>(json);
            return bookings;
        }
        
        // A public add booking method
        public bool AddBooking(Booking booking)
        {
            // loads all bookings first from LoadBookings() method
            List<Booking> bookings = LoadAllBookings();

            // GenerateNewBookingId(bookings) loops through "bookings" to generate a new iD
            booking._BookingId = GenerateNewBookingId(bookings);

            // adds the new booking to the List<>
            bookings.Add(booking);
            
            // this method saves the new booking in the JSON file.
            SaveBookings(bookings);
            
            
            return true;
        }
        
        // Method to get booking by Id
        public Booking GetBookingById(int id)
        {
            foreach (Booking booking in LoadAllBookings())
            {
                if (booking._BookingId == id)
                {
                    return booking;
                }
            }
            return null;
        }
    }
}