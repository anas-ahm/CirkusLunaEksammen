using CirkusLunaLibrary.Model;
using CirkusLunaLibrary.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CirkusLuna.Pages.AdminPages
{
    public class CreateNewNewsModel : PageModel
    {
        // properties
        public int _NewsId { get; set; }
        
        // Constructor
        public void OnGet(int NewsId)
        {
            _NewsId = NewsId;
        }
        
        // creating service slot to be used
        private readonly NewsService _newsService;
        
        // connecting to service
        public CreateNewNewsModel(NewsService newsService)
        {
            _newsService = newsService;
        }

        // bool property to turn true once news is added
        public bool newsAdded = false;

        public IActionResult OnPostNews()
        {
            // creating new news object
            News news = new News();

            // filling in news objects with data from form.
            news._Title = Request.Form["Title"];
            news._Text = Request.Form["Text"];

            // calling add news method
            _newsService.AddNews(news);

            newsAdded = true;
            
            return Page();
        }
    }
}