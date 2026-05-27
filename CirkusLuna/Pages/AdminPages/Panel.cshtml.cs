using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CirkusLunaLibrary.Model;
using CirkusLunaLibrary.Service;

namespace CirkusLuna.Pages.AdminPages
{
    public class AdminModel : PageModel
    {
        
        // Properties
        public List<Admin> _Admins { get; set; } 
        public List<Artist> _Artists { get; set; }
        public List<News> _News { get; set; }
        public List<Show> _Show { get; set; }
        
        
        // Creating Service Slot
        private readonly AdminService _adminService;
        private readonly ArtistService _artistService;
        private readonly NewsService _newsService;
        private readonly ShowService _showService;
        
        
        // Service Constructor
        public AdminModel(AdminService adminService, ArtistService artistService, NewsService newsService, ShowService showService)
        {
            _adminService = adminService;
            _artistService = artistService;
            _newsService = newsService;
            _showService = showService;
        }
        
        
        public void OnGet()
        {
            // Calling method to get all admins and puts them into "Admins" property
            _Admins = _adminService.LoadAllAdmins();
            _Artists = _artistService.LoadAllArtists();
            _News = _newsService.LoadAllNews();
            _Show = _showService.LoadAllShows();
        }
        
        
    }
}