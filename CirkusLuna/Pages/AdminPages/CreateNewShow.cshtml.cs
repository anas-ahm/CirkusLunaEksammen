using CirkusLunaLibrary.Model;
using CirkusLuna.Pages.AdminPages;
using CirkusLunaLibrary.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CirkusLuna.Pages.AdminPages
{
    public class CreateNewShowModel : PageModel
    {
        // properties
        public int _ShowId { get; set; }
        public List<Artist> AllArtists { get; set; }
        
        public void OnGet(int ShowId)
        {
            _ShowId = ShowId;
            
            // loading all artists into AllArtist property
            AllArtists = _artistService.LoadAllArtists();
        }
        
        // creating service slot to be used
        private readonly ShowService _showService;
        private readonly ArtistService _artistService;
        
        // connecting to service
        public CreateNewShowModel(ShowService showService, ArtistService artistService)
        {
            _showService = showService;
            _artistService = artistService;
        }

        // bool property to turn true once show is added
        public bool showAdded = false;

        public IActionResult OnPostShow()
        {
            // creating new show object
            Show show = new Show();

            // filling in show objects with data from form.
            show._Address = Request.Form["Address"];
            show._DateWithTime = DateTime.Parse(Request.Form["DateTime"]);
            show._City = Request.Form["City"];
            show._MaxParking = int.Parse(Request.Form["MaxParkingSlots"]);
            show._MaxNormalSeats = int.Parse(Request.Form["MaxSeats"]);
            show._MaxVipSeats = int.Parse(Request.Form["MaxVipSeats"]);
            
            // Creating a list of strings, where the selected Artist's names will be saved
            // ToList() is a method to put all the checkboxes with value "SelectedArtists" into a list
            List<string> SelectedArtistIds = Request.Form["SelectedArtists"].ToList(); 
            
            // creating a new list to put in all the selected artists in.
            show._Artist = new List<Artist>();
            
            // foreach loop that goes through all artists in SelectedArtistIds to add
            // the right artists to the show
            foreach (string artistId in SelectedArtistIds)
            {
                Artist artist = _artistService.GetArtistById(int.Parse(artistId));
                if (artist != null)
                {
                    show._Artist.Add(artist);
                }
            }

            // calling method to generate right amount of seats based on form input
            show.GenerateSeats();
            
            // calling add show method
            _showService.AddShow(show);

            showAdded = true;
            
            return Page();
        }
    }
}