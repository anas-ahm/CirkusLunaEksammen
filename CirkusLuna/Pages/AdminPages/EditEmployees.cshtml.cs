using CirkusLunaLibrary.Service;
using CirkusLunaLibrary.Model;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;

namespace CirkusLuna.Pages.AdminPages
{
    public class EditEmployeesModel : PageModel
    {
        // Creating Service Slot
        private readonly AdminService _adminService;
        private readonly ArtistService _artistService;

        // Properties
        public Admin Admin { get; set; }
        public Artist Artist { get; set; }

        // properties for Edit
        public bool editSuccesAdmin { get; set; }
        public bool editSuccesArtist { get; set; }
        
        // property for Deletion
        public bool Deleted { get; set; }

        // Services Constructor
        public EditEmployeesModel(AdminService adminService, ArtistService artistService)
        {
            _adminService = adminService;
            _artistService = artistService;
        }


        // int? means that all invalid id's will be set to null
        public IActionResult OnGet(int? adminId, int? artistId)
        {
            if (adminId.HasValue && adminId > 0)
            {
                Admin = _adminService.GetAdminById(adminId.Value);
            }

            if (artistId.HasValue && artistId > 0)
            {
                Artist = _artistService.GetArtistById(artistId.Value);
            }
            
            return Page();
        }

        // OnPost that takes the values directly from the form in the cshtml file.
        public IActionResult OnPostSubmitButtonAdmin(int adminId, string Name, int Age, string Email, string PhoneNumber)
        {
            // Creating new object that will replace old one, after submitting OnPostButton
            Admin newAdmin = new Admin();

            // building new object with new values
            newAdmin._Id = adminId;
            newAdmin._Name = Name;
            newAdmin._Age = Age;
            newAdmin._Email = Email;
            newAdmin._PhoneNumber = PhoneNumber;

            // calling add admin method with new values
            _adminService.EditAdmin(newAdmin);

            Admin = _adminService.GetAdminById(adminId);
            editSuccesAdmin = true;

            return Page();
        }
        
        // OnPost that takes the values directly from the form in the cshtml file.
        public IActionResult OnPostSubmitButtonArtist(int artistId, string Name, int Age, string Email, string PhoneNumber)
        {
            // Creating new object that will replace old one, after submitting OnPostButton
            Artist newArtist = new Artist();

            // building new object with new values
            newArtist._Id = artistId;
            newArtist._Name = Name;
            newArtist._Age = Age;
            newArtist._Email = Email;
            newArtist._PhoneNumber = PhoneNumber;

            // calling add artist method with new values
            _artistService.EditArtist(newArtist);

            Artist = _artistService.GetArtistById(artistId);
            editSuccesArtist = true;

            return Page();
        }
        

        // Delete admin
        public IActionResult OnPostDeleteAdmin(int adminId)
        {
            
            _adminService.DeleteAdmin(adminId);
            
            Deleted = true;
            return RedirectToPage("/AdminPages/Panel"); 
        }
        
        // Delete Artist
        public IActionResult OnPostDeleteArtist(int artistId)
        {
            
            _artistService.DeleteArtist(artistId);
            
            Deleted = true;
            return RedirectToPage("/AdminPages/Panel"); 
        }

}
}