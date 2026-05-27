using Microsoft.AspNetCore.Mvc.RazorPages;
using CirkusLunaLibrary.Model;
using CirkusLunaLibrary.Service;

namespace CirkusLuna.Pages;

public class IndexModel : PageModel
{
    // Properties
    public List<News> AllNews { get; set; }
    public List<Show> AllShows { get; set; }
    public string _FilterCity { get; set; }
    public DateOnly _FilterDate { get; set; }
    
    // creating service slot
    private readonly NewsService _newsService;
    private readonly ShowService _showService;
    
    // Connecting to service
    public IndexModel(NewsService newsService, ShowService showService)
    {
        _newsService = newsService;
        _showService = showService;
    }
    
    public void OnGet(string FilterCity, DateOnly FilterDate, string sort)
    {
        // loading all shows and news
        AllNews = _newsService.LoadAllNews();
        AllShows = _showService.LoadAllShows();
        
        _FilterCity = FilterCity;
        _FilterDate = FilterDate;
        
        // Creating a new list where all filtered shows get put into
        List<Show> FilteredShows = new List<Show>();

        foreach (Show show in AllShows)
        {
            // string.IsNullOrEmpty(FilterCity) = if the filterCity input is left empty, we pass it through
            // show._City == FilterCity = if the entered city matches the city in the list, we pass it through
            bool cityMatch = string.IsNullOrEmpty(FilterCity) || show._City.Contains(FilterCity, StringComparison.OrdinalIgnoreCase);
            
            // FilterDate == default = if the date input is left empty, give it the default value (same as nothing)
            // DateOnly.FromDateTime(show._DateWithTime) == FilterDate; = if entered date matches city date, pass it through
            bool dateMatch = FilterDate == default || DateOnly.FromDateTime(show._DateWithTime) == FilterDate;

            // if cityMatch and dateMatch is true, add the show to the filter
            if (cityMatch && dateMatch)
            {
                FilteredShows.Add(show);
            }
        }
        

        // Bubble sort algoritm
        if (sort == "cityName")
        {
            FilteredShows = _showService.SortShowsByCity(FilteredShows);
        }

        AllShows = FilteredShows;
        
    }
}
