using System.Text.Json; // allows us to use json
using CirkusLunaLibrary.RepositoryInterface;
using CirkusLunaLibrary.Model;

namespace CirkusLunaLibrary.Repository
{
    public class ShowRepository : IShowRepository
    {
        // saving the json file paths to be used easier 
        private string _FilePathShows = "Data/Shows.json";
       
        
        // This is a private method that generates a new id for when adding a new person to the system
        // it loops through all the employees in the system, looking for the highest number
        // once the highest number is found, it takes its value and adds another +1
        private int GenerateNewShowId(List<Show> shows)
        {
            if (shows.Count == 0)
            {
                return 1;
            }

            int maxId = 0;

            foreach (Show show in shows)
            {
                if (show._ShowId > maxId)
                {
                    maxId = show._ShowId;
                }
            }
            
            return maxId + 1;
        }
        
        // load show list from json file 
        public List<Show> LoadAllShows()
        {
            // if the file doesnt exist, return an empty show list
            if (!File.Exists(_FilePathShows))
            {
                return new List<Show>();
            }
            
            // reads the json file and returns the data as a string
            string json = File.ReadAllText(_FilePathShows);
            
            // if the json file is empty, return an empty list
            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<Show>();
            }
            
            // checking if json file contains "null" inside it
            // its possible for a json file to contain the word "null" and therefore wont catch it in previous line
            if (json == "null" || json == "Null")
            {
                return new List<Show>();
            }

            // Converts all the shows from a string back into a list.
            List<Show> shows = JsonSerializer.Deserialize<List<Show>>(json);
            return shows;
        }
        
        // saves a new object into the json file
        private void SaveShows(List<Show> shows)
        {
            // makes the json file easier to read with writeInteded true
            JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
            
            // Converts shows back into a json string
            string json = JsonSerializer.Serialize(shows, options);
            
            // Writes the json string into the JSON file.
            // if the json string already exists, it overrides it.
            File.WriteAllText(_FilePathShows, json); 
        }
        
        // A public add show method
        public bool AddShow(Show show)
        {
            // loads all shows first from LoadShows() method
            List<Show> shows = LoadAllShows();

            // GenerateNewshowId(shows) loops through "shows" to generate a new iD
            show._ShowId = GenerateNewShowId(shows);

            // adds the new show to the List<>
            shows.Add(show);
            
            // this method saves the new show in the JSON file.
            SaveShows(shows);
            
            
            return true;
        }
        
        // Method to delete show by id
        public void DeleteShow(int id)
        {
            
            // putting the full show list into "shows"
            List<Show> shows = LoadAllShows();
            Show showToDelete = null;
            
            // loops through all shows until the same id matches
            foreach (Show show in shows)
            {
                if (show._ShowId == id)
                {
                    // once match is found, we put the show to be deleted into "showToDelete"
                    showToDelete = show;
                }
            }

            // Deletes the found show
            if (showToDelete != null)
            {
                shows.Remove(showToDelete); // telling it what to delete
                SaveShows(shows); // saves the new updated list post deletion
            }
            else
            {
                // throw exception if show to delete is not found
                throw new Exception("Show to delete not found!");
            }
        }

        public void EditShow(Show show)
        {
            // loads all shows
            List<Show> shows = LoadAllShows();
            Show showToDelete = null;

            foreach (Show showToLoop in shows)
            {
                if (showToLoop._ShowId == show._ShowId)
                {
                    showToDelete = showToLoop;
                }
            }

            // we're checking if showToDelete does contain an show or not.
            // if it does, it gets edited normally
            // if it doesnt, we skip and sends out an exception
            if (showToDelete != null)
            {
                // deletes current show
                shows.Remove(showToDelete);
                
                // adds new show
                shows.Add(show);
            
                // saves new show
                SaveShows(shows);
            }
            else
            {
                // exception if show wasn't found
                throw new Exception("Show not found");
            }
            
        }
        
        // Method to get show by Id
        public Show GetShowById(int id)
        {
            foreach (Show show in LoadAllShows())
            {
                if (show._ShowId == id)
                {
                    return show;
                }
            }
            
            // returns exception if it couldnt find show
            throw new Exception("Couldnt find show!");
        }
    } 
}