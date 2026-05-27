using System.Text.Json; // allows us to use json
using CirkusLunaLibrary.RepositoryInterface;
using CirkusLunaLibrary.Model;

namespace CirkusLunaLibrary.Repository
{
    public class AdminRepository : IAdminRepository
    {
        // saving the json file paths to be used easier 
        private string _FilePathAdmins = "Data/Admins.json";
       
        
        // This is a private method that generates a new id for when adding a new person to the system
        // it loops through all the employees in the system, looking for the highest number
        // once the highest number is found, it takes its value and adds another +1
        private int GenerateNewAdminId(List<Admin> admins)
        {
            if (admins.Count == 0)
            {
                return 1;
            }

            int maxId = 0;

            foreach (Admin admin in admins)
            {
                if (admin._Id > maxId)
                {
                    maxId = admin._Id;
                }
            }
            
            return maxId + 1;
        }
        
        // load admin list from json file 
        public List<Admin> LoadAllAdmins()
        {
            // if the file doesnt exist, return an empty Admin list
            if (!File.Exists(_FilePathAdmins))
            {
                return new List<Admin>();
            }
            
            // reads the json file and returns the data as a string
            string json = File.ReadAllText(_FilePathAdmins);
            
            // if the json file is empty, return an empty list
            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<Admin>();
            }
            
            // checking if json file contains "null" inside it
            // its possible for a json file to contain the word "null" and therefore wont catch it in previous line
            if (json == "null" || json == "Null")
            {
                return new List<Admin>();
            }

            // Converts all the admins from a string back into a list.
            List<Admin> admins = JsonSerializer.Deserialize<List<Admin>>(json);
            return admins;
        }
        
        // saves a new object into the json file
        private void SaveAdmins(List<Admin> admins)
        {
            // makes the json file easier to read with writeInteded true
            JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
            
            // Converts admins back into a json string
            string json = JsonSerializer.Serialize(admins, options);
            
            // Writes the json string into the JSON file.
            // if the json string already exists, it overrides it.
            File.WriteAllText(_FilePathAdmins, json); 
        }
        
        // A public add admin method
        public bool AddAdmin(Admin admin)
        { 
            // loads all admins first from LoadAdmins() method
            List<Admin> admins = LoadAllAdmins();

            // GenerateNewAdminId(admins) loops through "admins" to generate a new iD
            admin._Id = GenerateNewAdminId(admins);

            // adds the new admin to the List<>
            admins.Add(admin);
            
            // this method saves the new admin in the JSON file.
            SaveAdmins(admins);
                
            return true;
        }
        
        // Method to delete admin by id
        public void DeleteAdmin(int id)
        {
            
            // putting the full admin list into "admins"
            List<Admin> admins = LoadAllAdmins();
            Admin adminToDelete = null;
            
            // loops through all admins until the same id matches
            foreach (Admin admin in admins)
            {
                if (admin._Id == id)
                {
                    // once match is found, we put the admin to be deleted into "adminToDelete"
                    adminToDelete = admin;
                }
            }

            // Deletes the found admin
            if (adminToDelete != null)
            {
                admins.Remove(adminToDelete); // telling it what to delete
                SaveAdmins(admins); // saves the new updated list post deletion
            }
            else
            {
                // throw exception if admin to delete is not found
                throw new Exception("Admin to delete not found!");
            }
        }

        public void EditAdmin(Admin admin)
        {
            // loads all admins
            List<Admin> admins = LoadAllAdmins();
            Admin adminToDelete = null;

            foreach (Admin adminToLoop in admins)
            {
                if (adminToLoop._Id == admin._Id)
                {
                    adminToDelete = adminToLoop;
                }
            }
            
            // we're checking if adminToDelete does contain an admin or not.
            // if it does, it gets edited normally
            // if it doesnt, we skip and sends out an exception
            if (adminToDelete != null)
            {
                // deletes current admin
                admins.Remove(adminToDelete);
                
                // adds new admin
                admins.Add(admin);
            
                // saves new admin
                SaveAdmins(admins);
            }
            else
            {
                // exception if admin to delete wasn't found
                throw new Exception("Admin not found");
            }
        }
        
        // Method to get admin by Id
        public Admin GetAdminById(int id)
        {
            foreach (Admin admin in LoadAllAdmins())
            {
                if (admin._Id == id)
                {
                    return admin;
                }
            }

            // returns excemption if it couldnt find admin
            throw new Exception("Couldnt find admin!");
        }
    } 
}