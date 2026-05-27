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
            return _AdminRepository.GetAdminById(id);
        }
        
        
        // Delete admin 
        public void DeleteAdmin(int id)
        {
            _AdminRepository.DeleteAdmin(id);
        }
        
        
        // Edit Admin
        public void EditAdmin(Admin admin)
        {
            _AdminRepository.EditAdmin(admin);
        }
        
        

    }
}