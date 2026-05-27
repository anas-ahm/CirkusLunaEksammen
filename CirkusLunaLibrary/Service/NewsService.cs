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
            if (news != null)
            {
                return _NewsRepository.AddNews(news);
            }
            else
            {
                throw new Exception("Couldnt create a new admin. are you sure all parameters are passed through?");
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
            return _NewsRepository.GetNewsById(id);
        }
        
        
        // Delete news 
        public void DeleteNews(int id)
        {
            _NewsRepository.DeleteNews(id);
        }
        
        
        // Edit News
        public void EditNews(News news)
        {
            _NewsRepository.EditNews(news);
        }
        
        

    }
}