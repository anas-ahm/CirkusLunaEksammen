using CirkusLunaLibrary.Model;

namespace CirkusLunaLibrary.RepositoryInterface
{
    public interface INewsRepository
    {
        List<News> LoadAllNews();
        void SaveNews(List<News> news);
        bool AddNews(News news);
        News GetNewsById(int id);
        void EditNews(News news);
        void DeleteNews(int id);
        

    }
}

