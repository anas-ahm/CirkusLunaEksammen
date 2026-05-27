using CirkusLunaLibrary.Model;

namespace CirkusLunaLibrary.RepositoryInterface
{
    public interface IArtistRepository
    {
        bool AddArtist(Artist artist);
        List<Artist> LoadAllArtists();
        Artist GetArtistById(int id);
        void DeleteArtist(int id);
        void EditArtist(Artist artist);
    }
}
