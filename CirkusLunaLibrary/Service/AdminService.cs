using CirkusLunaLibrary.Model;
using CirkusLunaLibrary.RepositoryInterface;

namespace CirkusLunaLibrary.Service
{
    public class AdminService
    {
        // Repository connection
        private readonly IAdminRepository _AdminRepository;
        
        
        // Constructor that gets the admin repository
        public AdminService(IAdminRepository AdminRepository)
        {
            _AdminRepository = AdminRepository;
        }
        
        
        // Add Admin method
        public bool AddAdmin(Admin admin)
        {
            if (admin == null)
            {
                throw new Exception("empty object passed throuh!");
            }
            
            if (admin != null)
            {
                return _AdminRepository.AddAdmin(admin);
            }
            else
            {
                throw new Exception("Couldnt create a new admin. are you sure all parameters are passed through?");
            }
        }
        
        
        // Load all admins method
        public List<Admin> LoadAllAdmins()
        {
            return _AdminRepository.LoadAllAdmins();
        }
        
        
        // Get admin by id
        public Admin GetAdminById(int id)
        {
            if (id == 0 || id == null)
            {
                throw new Exception("id is null or 0, are you sure you're passing it through?");
            }
            else
            {
                return _AdminRepository.GetAdminById(id);
            }
        }
        
        
        // Delete admin 
        public void DeleteAdmin(int id)
        {
            if (id == 0 || id == null)
            {
                throw new Exception("id is null or 0, are you sure you're passing it through?");
            }
            else
            {
                _AdminRepository.DeleteAdmin(id);
            }
        }
        
        
        // Edit Admin
        public void EditAdmin(Admin admin)
        {
            if (admin == null)
            {
                throw new Exception("admin is null are you sure you're passing it through correctly?");
            }
            else
            {
                _AdminRepository.EditAdmin(admin);
            }
        }
    }
}