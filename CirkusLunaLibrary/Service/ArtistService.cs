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
            if (artist == null)
            {
                throw new Exception("artist is null, are you sure you're passing it through?");
            }
            else
            {
                return _ArtistRepository.AddArtist(artist);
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
            if (id == 0 || id == null)
            {
                throw new Exception("id is null or 0, are you sure you're passing it through?");
            }
            else
            {
                return _ArtistRepository.GetArtistById(id);
            }
        }
        
        
        // Delete artist 
        public void DeleteArtist(int id)
        {
            if (id == 0 || id == null)
            {
                throw new Exception("id is null or 0, are you sure you're passing it through?");
            }
            else
            {
                _ArtistRepository.DeleteArtist(id);

            }
        }
        
        
        // Edit Artist
        public void EditArtist(Artist artist)
        {
            if (artist == null)
            {
                throw new Exception("artist is null, are you sure you're passing it through?");
            }
            else
            {
                _ArtistRepository.EditArtist(artist);
            }
        }
        
        

    }
}