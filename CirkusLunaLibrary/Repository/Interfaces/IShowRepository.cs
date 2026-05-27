using CirkusLunaLibrary.Model;

namespace CirkusLunaLibrary.RepositoryInterface
{
    public interface IShowRepository
    {
        List<Show> LoadAllShows();
        bool AddShow(Show show);
        void EditShow(Show show);
        Show GetShowById(int id);
        void DeleteShow(int id);

    }
}