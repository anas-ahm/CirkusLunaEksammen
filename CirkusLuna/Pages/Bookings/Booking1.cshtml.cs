using Microsoft.AspNetCore.Mvc.RazorPages;
using CirkusLunaLibrary.Model;
using CirkusLunaLibrary.Service;
using Microsoft.AspNetCore.Mvc;

namespace CirkusLuna.Pages.Bookings;

public class Booking1Model : PageModel
{
    // Properties
    public Show Show { get; set; }
    public bool TicketLimit { get; set; }
    public bool IncorrectNumberType { get; set; }
    public int? normalTickets { get; set; }
    public int? vipTickets { get; set; }
    public int? childTickets { get; set; }
    public Booking newBooking { get; set; }
    
    
    // Creating service slot
    private readonly BookingService _bookingService;
    private readonly ShowService _showService;
    private readonly TicketService _ticketService;
    
    // Connecting to service slot
    public Booking1Model(BookingService bookingService, ShowService showService, TicketService ticketService)
    {
        _bookingService = bookingService;
        _showService = showService;
        _ticketService = ticketService;
    }

    public void OnGet(int? showId)
    {
        if (showId.HasValue && showId > 0)
        {
            Show = _showService.GetShowById(showId.Value);
        }
        
    }

    public IActionResult OnPostBooking(int showId)
    {
        // we load the show again in case there's an error and we load page() again
        // if we do that, the OnGet method will NOT run and therefore it cannot display the current show
        Show = _showService.GetShowById(showId);
        
        newBooking = new Booking();
        
        // Creating a new person to fill out
        Person customer = new Person();
        
        // filling out person info based on form input
        customer._Name = Request.Form["Name"];
        customer._Email = Request.Form["Email"];
        customer._PhoneNumber = Request.Form["Number"];

        // assign it to the booking
        newBooking._Customer = customer;
        
        
        // auto filling bookingDate
        newBooking._BookingDate = DateTime.Now;

        
        // getting show from showID in url.
        newBooking._ShowId = showId;

        
        // adding all ordered ticket types together 
        // ?? 0 means that if for instance normalTickets is null, use "0" instead.
        // its just a faster way of using an if else statement
        int ticketLimit = (normalTickets ?? 0) + (childTickets ?? 0) + (vipTickets ?? 0);
        
        if (ticketLimit > 12)
        {
            TicketLimit = true;
            return Page();
        }

        // if number in form is not 8 in lenght, turn IncorrectNumberType to true
        if (Request.Form["Number"].ToString().Length != 8)
        {
            IncorrectNumberType = true;
            return Page();
        }
        
        // getting ticketType based on id
        normalTickets = int.Parse(Request.Form["NormalTickets"]);
        childTickets  = int.Parse(Request.Form["ChildTickets"]);
        vipTickets    = int.Parse(Request.Form["VipTickets"]);
        

        // checking if user tries to book more than there's available seats
        if (ticketLimit > Show._AvailableNormalSeats + Show._AvailableVipSeats)
        {
            TicketLimit = true;
            return Page();
        }
        
        // storing all data into tempdata to be saved and used in Booking step 2
        TempData["Name"] = customer._Name;
        TempData["Email"] = customer._Email;
        TempData["Phone"] = customer._PhoneNumber;
        TempData["NormalTickets"] = normalTickets;
        TempData["ChildTickets"] = childTickets;
        TempData["VipTickets"] = vipTickets;
        TempData["ShowId"] = showId;

        return RedirectToPage("Booking2");
    }
}