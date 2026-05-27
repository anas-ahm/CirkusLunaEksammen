using System.Text.Json; // allows us to use json
using CirkusLunaLibrary.RepositoryInterface;
using CirkusLunaLibrary.Model;

namespace CirkusLunaLibrary.Repository
{
    public class ArtistRepository : IArtistRepository
    {
        // saving the json file paths to be used easier 
        private string _FilePathArtists = "Data/Artists.json";
        
        // This is a private method that generates a new id for when adding a new person to the system
        // it loops through all the employees in the system, looking for the highest number
        // once the highest number is found, it takes its value and adds another +1
        private int GenerateNewArtistId(List<Artist> artists)
        {
            if (artists.Count == 0)
            {
                return 1;
            }

            int maxId = 0;

            foreach (Artist artist in artists)
            {
                if (artist._Id > maxId)
                {
                    maxId = artist._Id;
                }
            }
            
            return maxId + 1;
        }
        
        
        // saves a new object into the json file
        private void SaveArtists(List<Artist> artists)
        {
            // makes the json file easier to read with writeInteded true
            JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
            
            // Converts artists back into a json string
            string json = JsonSerializer.Serialize(artists, options);
            
            // Writes the json string into the JSON file.
            // if the json string already exists, it overrides it.
            File.WriteAllText(_FilePathArtists, json); 
        }
        
        // load artist list from json file 
        public List<Artist> LoadAllArtists()
        {
            // if the file doesnt exist, return an empty artist list
            if (!File.Exists(_FilePathArtists))
            {
                return new List<Artist>();
            }
            
            // reads the json file and returns the data as a string
            string json = File.ReadAllText(_FilePathArtists);
            
            // if the json file is empty, return an empty list
            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<Artist>();
            }
            // checking if json file contains "null" inside it
            // its possible for a json file to contain the word "null" and therefore wont catch it in previous line
            if (json == "null" || json == "Null")
            {
                return new List<Artist>();
            }

            // Converts all the artists from a string back into a list.
            List<Artist> artists = JsonSerializer.Deserialize<List<Artist>>(json);
            return artists;
        }
        
        public bool AddArtist(Artist artist)
        {
            // loads all artists first from LoadAllArtists() method
            List<Artist> artists = LoadAllArtists();

            // GenerateNewArtistId(artists) loops through "artists" to generate a new iD
            artist._Id = GenerateNewArtistId(artists);

            // adds the new artist to the List<>
            artists.Add(artist);
            
            // this method saves the new artist in the JSON file.
            SaveArtists(artists);
            
            return true; 
        }
        
        // Method to delete artist by id
        public void DeleteArtist(int id)
        {
            
            // putting the full artist list into "artists"
            List<Artist> artists = LoadAllArtists();
            Artist artistToDelete = null;
            
            // loops through all artists until the same id matches
            foreach (Artist artist in artists)
            {
                if (artist._Id == id)
                {
                    // once match is found, we put the artist to be deleted into "artistToDelete"
                    artistToDelete = artist;
                }
            }

            // Deletes the found artist
            if (artistToDelete != null)
            {
                artists.Remove(artistToDelete); // telling it what to delete
                SaveArtists(artists); // saves the new updated list post deletion
            }
            else
            {
                // throw exception if artist to delete is not found
                throw new Exception("Artist to delete not found!");
            }
        }

        public void EditArtist(Artist artist)
        {
            // loads all artists
            List<Artist> artists = LoadAllArtists();
            Artist artistToDelete = null;

            foreach (Artist artistToLoop in artists)
            {
                if (artistToLoop._Id == artist._Id)
                {
                    artistToDelete = artistToLoop;
                }
            }

            // we're checking if artistToDelete does contain an artist or not.
            // if it does, it gets edited normally
            // if it doesnt, we skip and sends out an exception
            if (artistToDelete != null)
            {
                // deletes current artist
                artists.Remove(artistToDelete);
                
                // adds new artist
                artists.Add(artist);
            
                // saves new artist
                SaveArtists(artists);
            }
            else
            {
                // exception if artist wasn't found
                throw new Exception("Artist not found");
            }
            
        }
        
        // Method to get artist by Id
        public Artist GetArtistById(int id)
        {
            foreach (Artist artist in LoadAllArtists())
            {
                if (artist._Id == id)
                {
                    return artist;
                }
            }
            
            // returns exception if it couldnt find artist
            throw new Exception("Couldnt find artist!");
        }
    }
}