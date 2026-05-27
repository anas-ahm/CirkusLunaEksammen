using CirkusLunaLibrary.Service;
using CirkusLunaLibrary.Model;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;

namespace CirkusLuna.Pages.AdminPages
{
    public class EditShowModel : PageModel
    {
        // Creating Properties
        public Show CurrentShow { get; set; }
        public string CurrentDate { get; set; }
        public int _showId { get; set; }
        public List<Artist> AllArtists { get; set; }
        
        
        // Creating service slot
        private readonly ShowService _showService;
        private readonly ArtistService _artistService;
        
        
        // Connecting to service
        public EditShowModel(ShowService showService, ArtistService artistService)
        {
            _showService = showService;
            _artistService = artistService;
        }
        
        
        // creating boolian values for confirmation of editing or deletion
        public bool Deleted = false;
        public bool editSuccesShow = false;


        public void OnGet(int? showId)
        {

            if (showId.HasValue && showId > 0)
            {
                CurrentShow = _showService.GetShowById(showId.Value);
                
                _showId = showId.Value;
            
                CurrentDate = CurrentShow._DateWithTime.ToString("yyyy-MM-ddTHH:mm", System.Globalization.CultureInfo.InvariantCulture);
            
                // loading all artists into AllArtist property
                AllArtists = _artistService.LoadAllArtists();
            }
        }
        
        
        public IActionResult OnPostEditShow(int showId)
        {
            // creating new show object
            Show newShow = new Show();
            
            // filling in new show object's properties
            newShow._ShowId = showId;
            newShow._Address = Request.Form["Address"];
            newShow._DateWithTime = DateTime.Parse(Request.Form["DateTime"]);
            newShow._City = Request.Form["City"];
            newShow._MaxParking = int.Parse(Request.Form["MaxParkingSlots"]);
            newShow._MaxNormalSeats = int.Parse(Request.Form["MaxSeats"]);
            newShow._MaxVipSeats = int.Parse(Request.Form["MaxVipSeats"]);

            // Creating a list of strings, where the selected Artist's names will be saved
            // ToList() is a method to put all the checkboxes with value "SelectedArtists" into a list
            List<string> SelectedArtistIds = Request.Form["SelectedArtists"].ToList(); 
            
            // creating a new list to put in all the selected artists in.
            newShow._Artist = new List<Artist>();
            
            foreach (string artistId in SelectedArtistIds)
            {
                Artist artist = _artistService.GetArtistById(int.Parse(artistId));
                if (artist != null)
                {
                    newShow._Artist.Add(artist);
                }
            }
            
            _showService.EditShow(newShow);
            
            editSuccesShow = true;

            return Page();
        }
        
        
        // OnPost method for when clicking the delete button
        public IActionResult OnPostDeleteShow(int showId)
        {
            _showService.DeleteShow(showId);
            
            Deleted = true;
            return RedirectToPage("/Admin/Panel"); 
        }
    }
}