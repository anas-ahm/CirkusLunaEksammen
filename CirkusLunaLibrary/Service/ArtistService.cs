using CirkusLunaLibrary.Model;
using CirkusLunaLibrary.RepositoryInterface;

namespace CirkusLunaLibrary.Service
{
    public class ArtistService
    {
        // Repository connection
        private readonly IArtistRepository _ArtistRepository;
        
        
        // Constructor that gets the artist repository
        public ArtistService(IArtistRepository ArtistRepository)
        {
            _ArtistRepository = ArtistRepository;
        }
        
        
        // Add Artist method
        public bool AddArtist(Artist artist)
        {
            if (artist != null)
            {
                return _ArtistRepository.AddArtist(artist);
            }
            else
            {
                throw new Exception("Couldnt create a new admin. are you sure all parameters are passed through?");
            }
        }
        
        
        // Load all artists method
        public List<Artist> LoadAllArtists()
        {
            return _ArtistRepository.LoadAllArtists();
        }
        
        
        // Get artist by id
        public Artist GetArtistById(int id)
        {
            return _ArtistRepository.GetArtistById(id);
        }
        
        
        // Delete artist 
        public void DeleteArtist(int id)
        {
            _ArtistRepository.DeleteArtist(id);
        }
        
        
        // Edit Artist
        public void EditArtist(Artist artist)
        {
            _ArtistRepository.EditArtist(artist);
        }
        
        

    }
}