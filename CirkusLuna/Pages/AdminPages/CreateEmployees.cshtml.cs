using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CirkusLunaLibrary.Service;
using CirkusLunaLibrary.Model;

namespace CirkusLuna.Pages.AdminPages
{
    public class CreateEmployeesModel : PageModel
    {
        // properties 
        public int _AdminId;
        public int _ArtistId;
        public bool IncorrectNumberType { get; set; }

        
        
        // this runs everytime the page loads or reloads
        public void OnGet(int AdminId, int ArtistId)
        {
            _AdminId = AdminId;
            _ArtistId = ArtistId;
        }
        
        
        // Creating service slot to be used
        private readonly AdminService _adminService;
        private readonly ArtistService _artistService;
        
        
        // Connecting to AdminService
        public CreateEmployeesModel(AdminService adminService, ArtistService artistService)
        {
            _adminService = adminService;
            _artistService = artistService;
        }

        
        // creating a bool for if submission was succesfull or not
        public bool adminCreatedSucces = false;
        public bool artistCreatedSucces = false;
        
        
        // this method runs once the Admin formular has been submitted
        public IActionResult OnPostAdmin()
        {
            // Creating the new admin object
            Admin newAdmin = new Admin();
            
            // Filling in the new admin object's properties - adminId is excluded since repository handles it
            newAdmin._Name = Request.Form["Name"];
            newAdmin._Age = int.Parse(Request.Form["Age"]); // parsing the age from string to int
            newAdmin._Email = Request.Form["Email"];
            newAdmin._PhoneNumber = Request.Form["Number"];
            
            // if number in form is not 8 in lenght, turn IncorrectNumberType to true
            if (Request.Form["Number"].ToString().Length != 8)
            {
                IncorrectNumberType = true;
                return Page();
            }

            // Run the new admin object into the AddAdmin method through adminService.
            _adminService.AddAdmin(newAdmin);
            
            // admin added confirmation
            adminCreatedSucces = true;
            
            return Page();
        }
        
        
        // This method runs once the Artist formular has been submitted
        public IActionResult OnPostArtist()
        {
            // Creating the new artist object
            Artist newArtist = new Artist();
            
            // filling in artist object properties
            newArtist._Name = Request.Form["Name"];
            newArtist._Age = int.Parse(Request.Form["Age"]); // parsing the age from string to int
            newArtist._Email = Request.Form["Email"];
            newArtist._PhoneNumber = Request.Form["Number"];
            newArtist._Skill = Request.Form["Skill"];
            
            // if number in form is not 8 in lenght, turn IncorrectNumberType to true
            if (Request.Form["Number"].ToString().Length != 8)
            {
                IncorrectNumberType = true;
                return Page();
            }
            
            // Run the new artist object into the AddArtist method through adminService.
            _artistService.AddArtist(newArtist);
            
            // admin added confirmation
            artistCreatedSucces = true;
            
            return Page();
        }
        
    }
}