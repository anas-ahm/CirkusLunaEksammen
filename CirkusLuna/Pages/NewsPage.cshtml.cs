using CirkusLunaLibrary.Model;
using CirkusLunaLibrary.Service;

using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CirkusLuna.Pages;

public class NewsPageModel : PageModel
{
    // properties
    public News News { get; set; }
    
    // creating service slot
    private readonly NewsService _newsService;
    
    // Connecting to service
    public NewsPageModel(NewsService newsService)
    {
        _newsService = newsService;
    }

    public void OnGet(int newsId)
    {
        News = _newsService.GetNewsById(newsId);
    }
}