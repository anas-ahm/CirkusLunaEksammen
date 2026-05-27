using CirkusLunaLibrary.Model;
using CirkusLunaLibrary.RepositoryInterface;

namespace CirkusLunaLibrary.Service
{
    public class ShowService
    {
        // Repository connection
        private readonly IShowRepository _ShowRepository;
        
        // Constructor that gets the show repository
        public ShowService(IShowRepository ShowRepository)
        {
            _ShowRepository = ShowRepository;
        }
        
        
        // Add Show method
        public bool AddShow(Show show)
        {
            if (show != null)
            {
                return _ShowRepository.AddShow(show);
            }
            else
            {
                throw new Exception("Couldnt create a new admin. are you sure all parameters are passed through?");
            }
        }
        
        
        // Load all shows method
        public List<Show> LoadAllShows()
        {
            return _ShowRepository.LoadAllShows();
        }
        
        
        // Get show by id
        public Show GetShowById(int id)
        {
            return _ShowRepository.GetShowById(id);
        }
        
        
        // Delete show 
        public void DeleteShow(int id)
        {
            _ShowRepository.DeleteShow(id);
        }
        
        
        // Edit Show
        public void EditShow(Show show)
        {
            _ShowRepository.EditShow(show);
        }

        public List<Show> SortShowsByCity(List<Show> shows)
        {
            for (int i = 0; i < shows.Count - 1; i++)
            {
                for (int j = 0; j < shows.Count - i - 1; j++)
                {
                    if (string.Compare(shows[j]._City.ToLower(), shows[j + 1]._City.ToLower()) > 0)
                    {
                        Show temp = shows[j];
                        shows[j] = shows[j + 1];
                        shows[j + 1] = temp;
                    }
                }
            }

            return shows;
        }
        
    }
}