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
            if (show == null)
            {
                throw new Exception("Couldnt create a new admin. are you sure all parameters are passed through?");
            }
            else
            {
                return _ShowRepository.AddShow(show);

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
            if (id == 0 || id == null)
            {
                throw new Exception("id is null or 0, are you sure you're passing it through?");
            }
            else
            {
                return _ShowRepository.GetShowById(id);
            }
        }
        
        
        // Delete show 
        public void DeleteShow(int id)
        {
            if (id == 0 || id == null)
            {
                throw new Exception("id is null or 0, are you sure you're passing it through?");
            }
            else
            {
                _ShowRepository.DeleteShow(id);
            }
        }
        
        
        // Edit Show
        public void EditShow(Show show)
        {
            if (show == null)
            {
                throw new Exception("show is null, check if its passed through correctly");
            }
            else
            {
                _ShowRepository.EditShow(show);
            }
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