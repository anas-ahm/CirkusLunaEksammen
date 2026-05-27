using CirkusLunaLibrary.Service;
using CirkusLunaLibrary.Model;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;

namespace CirkusLuna.Pages.AdminPages
{
    public class EditNewsModel : PageModel
    {
        // Properties
        public News CurrentNews { get; set; }
        public News News { get; set; }
        
        
        // edit confirmation boolian
        public bool editSuccesNews = false;
        public bool Deleted = false;
        
        // creating service slot
        private readonly NewsService _newsService;
        
        // Connecting to news service
        public EditNewsModel(NewsService newsService)
        {
            _newsService = newsService;
        }

        // OnGet that gets the admin id when page loads.
        // OnGet looks in the url to find the newsId value that got passed through from panel.cshtml
        public IActionResult OnGet(int? newsId)
        {
            if (newsId.HasValue && newsId > 0)
            {
                CurrentNews = _newsService.GetNewsById(newsId.Value);
            }

            return Page();
        }

        // OnPost method for when submitting the edit formular. the newsId value is found in the url.
        public IActionResult OnPostEditNews(int newsId)
        {
            // generating new news object
            News newNews = new News();

            // building the object again
            newNews._NewsId = newsId;
            newNews._Title = Request.Form["Title"];
            newNews._Text = Request.Form["Text"];
            
            _newsService.EditNews(newNews);

            News = _newsService.GetNewsById(newsId);
            
            editSuccesNews = true;
            
            return Page();
        }
        
        // OnPost method for when clicking the delete button
        public IActionResult OnPostDeleteNews(int newsId)
        {
            _newsService.DeleteNews(newsId);
            
            Deleted = true;
            return RedirectToPage("/Admin/Panel"); 
        }
    }
}