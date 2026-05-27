using CirkusLunaLibrary.Model;

namespace CirkusLunaLibrary.RepositoryInterface
{
    public interface IAdminRepository
    {
        bool AddAdmin(Admin admin);
        List<Admin> LoadAllAdmins();
        Admin GetAdminById(int id);
        void DeleteAdmin(int id);
        void EditAdmin(Admin admin);
    }
}
