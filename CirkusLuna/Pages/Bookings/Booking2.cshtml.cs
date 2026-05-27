using System.Dynamic;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CirkusLunaLibrary.Model;
using CirkusLunaLibrary.Service;
using Microsoft.AspNetCore.Mvc;

namespace CirkusLuna.Pages.Bookings;

public class BookingModel2 : PageModel
{
    // Properties
    public string Name { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public int? NormalTickets { get; set; }
    public int? ChildTickets { get; set; }
    public int? VipTickets { get; set; }
    public int ShowId { get; set; }
    public List<Seat> AllSeats { get; set; }
    
    // creating service slot
    private readonly ShowService _showService;
    private readonly BookingService _bookingService;
    private readonly TicketService _ticketService;
    
    // connecting to service
    public BookingModel2(ShowService showService, BookingService bookingService, TicketService ticketService)
    {
        _showService = showService;
        _bookingService = bookingService;
        _ticketService = ticketService;
    }
    
    public void OnGet()
    {
        // putting all TempData back into properties
        // as string = saves it as a string
        // (int)/(int?) = saves it as an int
        Name = TempData["Name"] as string;
        Email = TempData["Email"] as string;
        Phone = TempData["Phone"] as string;
        NormalTickets = (int?)TempData["NormalTickets"];
        ChildTickets = (int?)TempData["ChildTickets"];
        VipTickets = (int?)TempData["VipTickets"];
        ShowId = (int)TempData["ShowId"];

        // loads all seats into AllSeats
        AllSeats = _showService.GetShowById(ShowId)._Seats;

    }
    
    

    public IActionResult OnPostConfirmSeats()
    {
        // loading showId, Normal Tickets and Vip tickets from form
        int showId = int.Parse(Request.Form["ShowId"]);
        int normalTickets = int.Parse(Request.Form["NormalTickets"]);
        int childTickets = int.Parse(Request.Form["ChildTickets"]);
        int vipTickets = int.Parse(Request.Form["VipTickets"]);
        
        // creating list for selected seats
        List<int> selectedSeats = new List<int>();
        
        // getting the show 
        Show show = _showService.GetShowById(showId);
        
        // these values are to count how many vip and normal seats that have been booked so people cant
        // select vip seats after choosing normal tickets
        int selectedVipCount = 0;
        int selectedNormalCount = 0;
        
        // loops through all seats and checks if they have been selected 
        // it returns a string value of each checked box and converts them into an int (the seatId)
        foreach (string value in Request.Form["selectedSeats"])
        {
            selectedSeats.Add(int.Parse(value));
        }
        
        
        // loops through each selected seat ID and finds the matching seat in the show
        // we then figure out if its VIP or normal
        foreach (int seatId in selectedSeats)
        {
            foreach (Seat seat in show._Seats)
            {
                // find the seat in the show that matches the selected seat ID
                if (seat._SeatId == seatId)
                {
                    if (seat._IsVip)
                    {
                        selectedVipCount++;
                    }
                    else
                    {
                        selectedNormalCount++;
                    }
                    break;
                }
            }
        }
        
        // Error if the selected seats is not the same as the amount as booked
        if (selectedVipCount != vipTickets || selectedNormalCount != childTickets + normalTickets)
        {
            // send them back with an error message
            ModelState.AddModelError("", "Please select exactly the right number of seats!");
            AllSeats = show._Seats;
            
            // reload properties so the page can render
            Name = Request.Form["Name"];
            Email = Request.Form["Email"];
            Phone = Request.Form["Number"];
            NormalTickets = normalTickets;
            ChildTickets = childTickets;
            VipTickets = vipTickets;
            ShowId = showId;
            
            return Page();
        }
        
        // foreach loop that goes through all selectedSeats and makes bookings out of them
        foreach (int seatId in selectedSeats)
        {

            // creating a placeholder for the seat
            Seat selectedSeat = null;
            
            foreach (Seat seat in show._Seats)
            {
                if (seat._SeatId == seatId)
                {
                    selectedSeat = seat;
                    break;
                }
            }

            // if selected seat is not null, start building the new seat
            // in other words, only runs if the seat was found
            if (selectedSeat != null)
            {
                Booking newBooking = new Booking();
                
                // changing the seat from available to unavailable
                selectedSeat._IsAvailable = false;
                
                // building the person
                Person customer = new Person();
                customer._Name = Request.Form["Name"];
                customer._Email = Request.Form["Email"];
                customer._PhoneNumber = Request.Form["Number"];

                newBooking._Customer = customer;
                newBooking._BookingDate = DateTime.Now;
                newBooking._ShowId = int.Parse(Request.Form["ShowId"]);
                newBooking._NumberOfTickets = normalTickets + vipTickets + childTickets;
                newBooking._Seat = selectedSeat;

                // in GetTicketById(), 1=normal, 2=child, 3=vip
                // if there's booked 2 child tickets and 2 normal, the first 2 tickets will be set as child tickets first
                if (selectedSeat._IsVip)
                {
                    newBooking._TicketType = _ticketService.GetTicketById(3);
                }
                else if (childTickets > 0)
                {
                    newBooking._TicketType = _ticketService.GetTicketById(2);
                    childTickets = childTickets - 1;
                }
                else
                {
                    newBooking._TicketType = _ticketService.GetTicketById(1);
                }

                _bookingService.AddBooking(newBooking);
            }
        }
        
        
        // save the show with updated seat availability
        _showService.EditShow(show);
        
        return Redirect("/Bookings/BookingConfirmation");
    }
}