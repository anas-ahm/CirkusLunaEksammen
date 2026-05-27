using CirkusLunaLibrary.Model;
using CirkusLunaLibrary.RepositoryInterface;

namespace CirkusLunaLibrary.Service
{
    public class NewsService
    {
        // Repository connection
        private readonly INewsRepository _NewsRepository;
        
        
        // Constructor that gets the news repository
        public NewsService(INewsRepository NewsRepository)
        {
            _NewsRepository = NewsRepository;
        }
        
        
        // Add News method
        public bool AddNews(News news)
        {
            if (news == null)
            {
                throw new Exception("Couldn't find news, check if all parameters are send correct!");
            }
            else
            {
                return _NewsRepository.AddNews(news);
            }
        }
        
        
        // Load all news method
        public List<News> LoadAllNews()
        {
            return _NewsRepository.LoadAllNews();
        }
        
        
        // Get news by id
        public News GetNewsById(int id)
        {
            if (id == null)
            {
                throw new Exception("id is null, are you sure you're passing it through?");
            }
            else
            {
                return _NewsRepository.GetNewsById(id);

            }
        }
        
        
        // Delete news 
        public void DeleteNews(int id)
        {
            if (id == null)
            {
                throw new Exception("Couldn't find news to delete");
            }
            else
            {
                _NewsRepository.DeleteNews(id);
            }
        }
        
        
        // Edit News
        public void EditNews(News news)
        {
            if (news == null)
            {
                throw new Exception("Couldn't find news to edit");
            }
            else
            {
                _NewsRepository.EditNews(news);
            }
        }
    }
}