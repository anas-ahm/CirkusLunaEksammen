using CirkusLunaLibrary.Service;
using CirkusLunaLibrary.Model;

public static class ConsoleMenu
{
    public static void Run(ShowService showService, NewsService newsService, AdminService adminService, ArtistService artistService)
    { 
        /* To navigate easily through this file, we'll suggest to use CTRL + f or CMD + f 
         * search for each title with following syntax: " // Create Show "
         *
         * here's all titles to search for
         * 
         * -- Show Options --
         * Create Show, Edit Show, Delete Show, get all Shows
         *
         * -- News Options --
         * Create News, Edit News, Delete News, get all News
         *
         * -- Admin / Artist Options --
         * Create Admin, Edit Admin, Delete Admin, get all Admins,
         * Create Artist, Edit Artist, Delete Artist, Get All Artists
         * 
         */
        
        while (true) 
        {
            Console.Clear(); 
            Console.WriteLine("CirkusLuna Options"); 
            Console.WriteLine(""); 
            Console.WriteLine("1. Show options"); 
            Console.WriteLine("2. News options"); 
            Console.WriteLine("3. Admin/Artist options"); 
            Console.WriteLine("4. Start web app");
            
            char input = Console.ReadKey(true).KeyChar; 
            
            
            
            
            // Show options
            if (input == '1') 
            { 
                while (true) 
                { 
                    Console.Clear(); 
                    Console.WriteLine("1. Create Show"); 
                    Console.WriteLine("2. Edit Show"); 
                    Console.WriteLine("3. Delete show"); 
                    Console.WriteLine("4. get all Shows"); 
                    Console.WriteLine("5. Go back");
                    
                    char optionInput = Console.ReadKey(true).KeyChar;

                    
                    
                    
                    // Create show
                    if (optionInput == '1')
                    {
                        Show newShow = new Show();
                        
                        // filling in show properties
                        Console.WriteLine("How many normal seats are there?"); 
                        newShow._MaxNormalSeats = Convert.ToInt32(Console.ReadLine());
                        
                        Console.WriteLine("How many vip seats are there?"); 
                        newShow._MaxVipSeats = Convert.ToInt32(Console.ReadLine());

                        Console.WriteLine("What City does the show play at");
                        newShow._City = Console.ReadLine();
                
                        Console.WriteLine("What is the address");
                        newShow._Address = Console.ReadLine();

                        Console.WriteLine("What date and time does it play? (format: dd-MM-yyyy HH:mm)");
                
                        // this loops continues untill user has put in a valid Date time format
                        while (true)
                        {
                            string dateInput = Console.ReadLine();

                            // if TryParse datetime fails, the else statement runs and user can try again
                            if (DateTime.TryParse(dateInput, out DateTime result))
                            {
                                newShow._DateWithTime = result;
                                break;
                            }
                            else
                            {
                                Console.WriteLine("Invalid date format, please try again.");
                            }
                        }
                
                        Console.WriteLine("How many parking slots are there?");
                        newShow._MaxParking = Convert.ToInt32(Console.ReadLine());
                

                        List<Artist> selectedArtists = new List<Artist>();
                        List<Artist> allArtists = artistService.LoadAllArtists();

                        Console.WriteLine("click the number for what artists you want to include");
                        Console.WriteLine("enter 'b' to continue ");
                        foreach (Artist artist in allArtists)
                        {
                            Console.WriteLine(artist._Id + " " + artist._Name);
                        }
                
                        // this loop goes through all show and checks if the inputted show id
                        // matches any of the show id's in AllShow list
                        while (true)
                        {
                            string selectedId = Console.ReadLine();
                            Artist artistFound = null;
    
                            // goes through each artist after submitting id you want to include
                            foreach (Artist artist in allArtists)
                            {
                                if (artist._Id.ToString() == selectedId)
                                {
                                    artistFound = artist;
                                    break;
                                }
                            }
    
                            // if the found artist is not an empty object, proceed to add them into the list
                            if (artistFound != null)
                            {
                                selectedArtists.Add(artistFound);
                                Console.WriteLine(artistFound._Name + " added!");
                            }
                            else
                            {
                                Console.WriteLine("Artist not found");
                            }

                            if (selectedId == "b")
                            {
                                break;
                            }
                        }

                        newShow._Artist = selectedArtists;

                        // calling service to add the noew show
                        showService.AddShow(newShow);

                        Console.Clear();
                        Console.WriteLine("Show Created!");
                        Console.WriteLine("---------------");
                        Console.WriteLine("Show ID: " + newShow._ShowId);
                        Console.WriteLine("Date: " + newShow._DateWithTime);
                        Console.WriteLine("Artists:");
                        foreach (Artist artist in newShow._Artist)
                        {
                            Console.WriteLine("  - " + artist._Name);
                        }

                        Console.WriteLine("");
                        Console.WriteLine("Enter any key to continue");
                        Console.ReadKey(true);

                    }

                    
                    
                    
                    // Edit show
                    if (optionInput == '2')
                    {
                        Console.WriteLine("What show do you want to edit");
                        
                        // putting all show into AllShow
                        List<Show> AllShows = showService.LoadAllShows();

                        // Listing all show in console with foreach loop
                        foreach (Show show in AllShows)
                        {
                            Console.WriteLine("Show id" + " - " + show._ShowId );
                        }

                        // creating properties to use for foreach loop later
                        string showInput = Console.ReadLine();
                        Show showToEdit = new Show();
                        
                        // this loop goes through all show and checks if the inputted show id
                        // matches any of the show id's in AllShow list
                        // if they match, we put in that show into "ShowToEdit"
                        while (true)
                        {
                            foreach (Show show in AllShows)
                            {
                                if (showInput == show._ShowId.ToString())
                                {
                                    showToEdit = show;
                                }
                            }
                            
                            break;
                        }
                        
                        // displaying current show info
                        Console.WriteLine("Current info:");
                        Console.WriteLine("City: " + showToEdit._City);
                        Console.WriteLine("Address: " + showToEdit._Address);
                        Console.WriteLine("Max Normal Seats: " + showToEdit._MaxNormalSeats);
                        Console.WriteLine("Max Vip Seats: " + showToEdit._MaxVipSeats);
                        Console.WriteLine("Max Parking: " + showToEdit._MaxParking);
                        Console.WriteLine("Date With Time: " + showToEdit._DateWithTime);
                        Console.WriteLine("Artists: ");
                        
                        foreach (Artist artist in showToEdit._Artist)
                        {
                            Console.WriteLine("  * " + artist._Name + " - " + artist._Skill );
                        }
                        Console.WriteLine("");
                        
                        // input section
                        Console.WriteLine("Input City");
                        showToEdit._City = Console.ReadLine();

                        Console.WriteLine("Input Address");
                        showToEdit._Address = Console.ReadLine();

                        Console.WriteLine("Input Max Normal Seats");
                        showToEdit._MaxNormalSeats = Convert.ToInt32(Console.ReadLine());

                        Console.WriteLine("Input Max Vip Seats");
                        showToEdit._MaxVipSeats = Convert.ToInt32(Console.ReadLine());

                        Console.WriteLine("Input Parking");
                        showToEdit._MaxParking = Convert.ToInt32(Console.ReadLine());
                        
                        Console.WriteLine("Input Date With Time (format: dd-MM-yyyy HH:mm)");
                        
                        // this loops continues untill user has put in a valid Date time format
                        while (true)
                        {
                            string dateInput = Console.ReadLine();
                            
                            // if TryParse datetime fails, the else statement runs and user can try again
                            if (DateTime.TryParse(dateInput, out DateTime result))
                            {
                                showToEdit._DateWithTime = result;
                                break;
                            }
                            else
                            {
                                Console.WriteLine("Invalid date format, please try again.");
                            }
                        }
                        
                        // Creating properties for the selection of artists
                        List<Artist> selectedArtists = new List<Artist>();
                        List<Artist> allArtists = artistService.LoadAllArtists();
                        
                        Console.WriteLine("click the number for what artists you want to include");
                        
                        // foreach loop that prints out all artists with their id and name
                        foreach (Artist artist in allArtists)
                        {
                            Console.WriteLine(artist._Id + " " + artist._Name);
                        }

                        Console.WriteLine("");
                        Console.WriteLine("enter 'b' to continue ");

                        // this while loop checks the input of the user and sees if it matches an artist's id. 
                        // if there's a match, that artist will be put into the list "selectedArtists"
                        while (true)
                        {
                            char artistInput = Console.ReadKey(true).KeyChar;

                            string selectedId = Console.ReadLine();
                            Artist artistFound = null;

                            // goes through each artist after submitting id you want to include
                            foreach (Artist artist in allArtists)
                            {
                                if (artist._Id.ToString() == selectedId)
                                {
                                    artistFound = artist;
                                    break;
                                }
                            }

                            // if the found artist is not an empty object, proceed to add them into the list
                            if (artistFound != null)
                            {
                                selectedArtists.Add(artistFound);
                                Console.WriteLine(artistFound._Name + " added!");
                            }
                            else
                            {
                                Console.WriteLine("Artist not found");
                            }

                            // click b to break the loop
                            if (artistInput == 'b')
                            {
                                break;
                            }
                        }
                        
                        showToEdit._Artist = selectedArtists;
                        
                        // calling service to editShow with new values
                        showService.EditShow(showToEdit);

                        // displaying new news values
                        Console.Clear();
                        Console.WriteLine("Show edited successfully!");
                        Console.WriteLine("Here's the new info:");
                        Console.WriteLine("Show ID: " + showToEdit._ShowId);
                        Console.WriteLine("City: " + showToEdit._City);
                        Console.WriteLine("Address: " + showToEdit._Address);
                        Console.WriteLine("Max Normal Seats: " + showToEdit._MaxNormalSeats);
                        Console.WriteLine("Max Vip Seats: " + showToEdit._MaxVipSeats);
                        Console.WriteLine("Max Parking: " + showToEdit._MaxParking);
                        Console.WriteLine("Date With Time: " + showToEdit._DateWithTime);
                        Console.WriteLine("Artists: ");

                        foreach (Artist artist in showToEdit._Artist)
                        {
                            Console.WriteLine("  * " + artist._Name + " - " + artist._Skill);
                        }

                        Console.WriteLine("");
                        Console.WriteLine("Enter any key to continue");
                        Console.ReadKey(true);
                    }
            
                    
                    
                    
                    // Delete show
                    if (optionInput == '3')
                    {
                        List<Show> AllShows = showService.LoadAllShows();

                        while (true)
                        {

                            Console.WriteLine("What show do you want to delete?");
                            Console.WriteLine("");

                            // lists all shows
                            foreach (Show show in AllShows)
                            {
                                Console.WriteLine("show id: " + show._ShowId);
                            }

                            // input for users to put in the show id they want to delete
                            string showInput = Console.ReadLine();

                            // click b to exit loop
                            if (showInput == "b" || showInput == "B")
                            {
                                break;
                            }

                            Show showFound = null;

                            // foreach loop that checks all shows if their id matches user's "showInput"
                            // if there's a match, we put the show into "showFound" to use for an if else statement afterwards
                            foreach (Show show in AllShows)
                            {
                                if (show._ShowId.ToString() == showInput)
                                {
                                    showFound = show;
                                }
                            }

                            if (showFound != null)
                            {
                                Console.WriteLine("Succesfully Deleted show id: " + showFound._ShowId);
                                showService.DeleteShow(showFound._ShowId);
                                Console.WriteLine("");
                                Console.WriteLine("enter any key to continue");
                                Console.ReadKey(true);
                                break;
                            }
                            else
                            {
                                Console.WriteLine("no show found!");
                                Console.WriteLine("");
                                Console.WriteLine("enter any key to continue");
                                Console.ReadKey(true);
                                break;
                            }
                        }
                    }
                    
                    
                    

                    // Get all shows
                    if (optionInput == '4')
                    {
                        List<Show> AllShows = showService.LoadAllShows();
                
                        foreach (Show show in AllShows)
                        {
                            Console.WriteLine("Show Id: " + show._ShowId);
                            Console.WriteLine("City: " + show._City);
                            Console.WriteLine("Address: " + show._Address);
                            Console.WriteLine("Date & time: " + show._DateWithTime);
                            Console.WriteLine("Max parking: " + show._MaxParking);
                            Console.WriteLine("Available normal seats: " + show._AvailableNormalSeats);
                            Console.WriteLine("Available Vip Seats: " +  show._AvailableVipSeats);
                            Console.WriteLine("Artists: ");
                    
                            foreach (Artist artist in show._Artist )
                            {
                                Console.WriteLine("  * " + artist._Name + " - " + artist._Skill);
                                Console.WriteLine();
                            }
                    
                            Console.WriteLine("");
                        }

                        Console.WriteLine("Click any button to go back");
                        Console.ReadKey(true);
                    }
            
                    
                    
                    
                    // go back to main menu
                    if (optionInput == '5')
                    {
                        break;
                    }
                    
                    // exception
                    else
                    {
                        Console.WriteLine("Invalid input");
                    } 
                }
            }
    
    
            
    
            // News options
            else if (input == '2')
            {
                while (true) 
                { 
                    Console.Clear();
                    Console.WriteLine("1. Create News");
                    Console.WriteLine("2. Edit News");
                    Console.WriteLine("3. Delete News");
                    Console.WriteLine("4. get all News");
                    Console.WriteLine("5. Go back");
        
                    char optionInput = Console.ReadKey(true).KeyChar;
            
                    
                    
            
                    // Create new news
                    if (optionInput == '1')
                    {
                        News newNews = new News();
                
                        Console.WriteLine("What is the title of the news?");
                        newNews._Title = Console.ReadLine();
                
                        Console.WriteLine("Write the news text now");
                        newNews._Text = Console.ReadLine();

                        newsService.AddNews(newNews);
                
                        Console.Clear();
                
                        Console.WriteLine("Here's the new news object:");
                        Console.WriteLine("");
                        Console.WriteLine(newNews._Title);
                        Console.WriteLine("");
                        Console.WriteLine(newNews._Text);
                        Console.WriteLine("");
                        Console.WriteLine("Enter any button to go back to news menu");
                        Console.ReadKey(true);
                    }
            
                    
                    
                    
                    // Edit news
                    if (optionInput == '2')
                    {
                        Console.WriteLine("What news do you want to edit");
                        
                        // putting all news into AllNews
                        List<News> AllNews = newsService.LoadAllNews();

                        // Listing all news in console with foreach loop
                        foreach (News news in AllNews)
                        {
                            Console.WriteLine(news._NewsId + " - " + news._Title);
                        }

                        // creating properties to use for foreach loop later
                        string newsInput = Console.ReadLine();
                        News newsToEdit = new News();
                        
                        // this loop goes through all news and checks if the inputted news id
                        // matches any of the news id's in AllNews list
                        // if they match, we put in that news into "newsToEdit"
                        while (true)
                        {
                            foreach (News news in AllNews)
                            {
                                if (newsInput == news._NewsId.ToString())
                                {
                                    newsToEdit = news;
                                }
                            }
                            
                            break;
                        }
                        
                        // displaying current news info
                        Console.WriteLine("Current info:");
                        Console.WriteLine("Title: " + newsToEdit._Title);
                        Console.WriteLine("Text: " + newsToEdit._Text);
                        Console.WriteLine("");
                        
                        // input section
                        Console.WriteLine("Input Title");
                        newsToEdit._Title = Console.ReadLine();
                        
                        Console.WriteLine("Input Text");
                        newsToEdit._Text = Console.ReadLine();
                        
                        // calling service to editnews with new values
                        newsService.EditNews(newsToEdit);

                        // displaying new news values
                        Console.Clear();
                        Console.WriteLine("News edited succesfull!");
                        Console.WriteLine("here's the new info:");
                        Console.WriteLine("name: " + newsToEdit._Title);
                        Console.WriteLine("Email: " + newsToEdit._Text);
                        Console.WriteLine("");

                        Console.WriteLine("Enter any key to continue");
                        Console.ReadKey(true);
                    }
                    
                    
                    
                    
                    // Delete news
                    if (optionInput == '3')
                    {
                        List<News> AllNews = newsService.LoadAllNews();
                
                        while (true)
                        {
                    
                            Console.WriteLine("What news do you want to delete?");
                            Console.WriteLine("");

                            // foreach loop that lists all news with id
                            foreach (News news in AllNews)
                            {
                                Console.WriteLine(news._NewsId + " " + news._Title);
                            }

                            string newsInput = Console.ReadLine();

                            if (newsInput == "b" || newsInput == "B")
                            {
                                break;
                            }
                    
                            News newsFound = null;

                            // foreach loop that checks all shows if their id matches user's "newsInput"
                            // if there's a match, we put the show into "newsFound" to use for an if else statement afterwards
                            foreach (News news in AllNews)
                            {
                                if (news._NewsId.ToString() == newsInput)
                                {
                                    newsFound = news;
                                }
                            }

                            if (newsFound != null)
                            {
                                Console.WriteLine("Succesfully Deleted " + newsFound._NewsId + " " + newsFound._Title);
                                newsService.DeleteNews(newsFound._NewsId);
                                Console.WriteLine("");
                                Console.WriteLine("enter any key to continue");
                                Console.ReadKey(true);
                                break;
                            }
                            else
                            {
                                Console.WriteLine("no news found!");
                                Console.WriteLine("");
                                Console.WriteLine("enter any key to continue");
                                Console.ReadKey(true);
                                break;
                            }
                        }
                    }
                    
                    
                    
                    
                    // Get all News
                    if (optionInput == '4')
                    {
                        List<News> AllNews = newsService.LoadAllNews();
                
                        foreach (News news in AllNews)
                        {
                            Console.WriteLine("News Id: " + news._NewsId);
                            Console.WriteLine("Title: " + news._Title);
                            Console.WriteLine("Text: " + news._Text);
                            Console.WriteLine("Date & time: " + news._Date);
                            Console.WriteLine("");
                        }

                        Console.WriteLine("Click any button to go back");
                        Console.ReadKey(true);
                    }
            
                    
                    
                    
                    // go back to main menu
                    if (optionInput == '5')
                    {
                        break;
                    }
            
                    // exception
                    else
                    {
                        Console.WriteLine("Invalid input");
                    }
                } 
            }
    
            
            
            
            // Employees (Admins & Artists)
            else if (input == '3')
            {
                while (true)
                {
                    Console.Clear();
                    Console.WriteLine("1. Create Admin");
                    Console.WriteLine("2. Edit Admin");
                    Console.WriteLine("3. Delete Admin");
                    Console.WriteLine("4. Get All Admins");
                    Console.WriteLine("5. Create Artist");
                    Console.WriteLine("6. Edit Artist");
                    Console.WriteLine("7. Delete Artist");
                    Console.WriteLine("8. Get All Artists");
                    Console.WriteLine("9. Go Back");
        
                    char optionInput = Console.ReadKey(true).KeyChar;
            
                    
                    
                    
                    // Create Admin
                    if (optionInput == '1')
                    {
                        Admin newAdmin = new Admin();
                        
                        Console.WriteLine("What is their name?");
                        newAdmin._Name = Console.ReadLine();
                        
                        Console.WriteLine("How old is the person?");
                        
                        Console.WriteLine("Input Age");
                        while (true)
                        {
                            string ageInput = Console.ReadLine();
                            if (int.TryParse(ageInput, out int age))
                            {
                                newAdmin._Age = age;
                                break;
                            }
                            Console.WriteLine("Invalid age, please enter a number!");
                        }
                        
                        Console.WriteLine("What is their Email?");
                        newAdmin._Email = Console.ReadLine();
                        
                        Console.WriteLine("What is their Phone Number");
                        newAdmin._PhoneNumber = Console.ReadLine();

                        adminService.AddAdmin(newAdmin);
                
                        Console.Clear();
                
                        Console.WriteLine("Here's the new Admin info:");
                        Console.WriteLine("");
                        Console.WriteLine("name: " + newAdmin._Name);
                        Console.WriteLine("");
                        Console.WriteLine("Email: " + newAdmin._Email);
                        Console.WriteLine("");
                        Console.WriteLine("Phone Number: " + newAdmin._PhoneNumber);
                        Console.WriteLine("");
                        Console.WriteLine("Age: " + newAdmin._Age);
                        Console.WriteLine("");
                        Console.WriteLine("Enter any button to go back to news menu");
                        Console.ReadKey(true);
                    }
            
                    
                    
                    
                    // Edit Admin
                    if (optionInput == '2')
                    { 
                        Console.WriteLine("What admin do you want to edit");
                        
                        // putting all admins into AllAdmins
                        List<Admin> AllAdmins = adminService.LoadAllAdmins();

                        // Listing all admins in console with foreach loop
                        foreach (Admin admin in AllAdmins)
                        {
                            Console.WriteLine(admin._Id + " - " + admin._Name);
                        }

                        // creating properties to use for foreach loop later
                        string adminInput = Console.ReadLine();
                        Admin adminToEdit = new Admin();
                        
                        // this loop goes through all admins and checks if the inputted admin id
                        // matches any of the admin id's in AllAdmins list
                        // if they match, we put in that admin into "adminsToEdit"
                        while (true)
                        {
                            foreach (Admin admin in AllAdmins)
                            {
                                if (adminInput == admin._Id.ToString())
                                {
                                    adminToEdit = admin;
                                }
                            }
                            
                            break;
                        }
                        
                        // displaying current admin info
                        Console.WriteLine("Current info:");
                        Console.WriteLine("name: " + adminToEdit._Name);
                        Console.WriteLine("Email: " + adminToEdit._Email);
                        Console.WriteLine("Phone Number: " + adminToEdit._PhoneNumber);
                        Console.WriteLine("Age: " + adminToEdit._Age);
                        Console.WriteLine("");
                        
                        // input section
                        Console.WriteLine("Input name");
                        adminToEdit._Name = Console.ReadLine();
                        
                        Console.WriteLine("Input Email");
                        adminToEdit._Email = Console.ReadLine();
                        
                        Console.WriteLine("Input Phone Number");
                        adminToEdit._PhoneNumber = Console.ReadLine();
                        
                        // loops untill you write a number
                        Console.WriteLine("Input Age");
                        while (true)
                        {
                            string ageInput = Console.ReadLine();
                            if (int.TryParse(ageInput, out int age))
                            {
                                adminToEdit._Age = age;
                                break;
                            }
                            Console.WriteLine("Invalid age, please enter a number!");
                        }
                        
                        // calling service to editadmin with new values
                        adminService.EditAdmin(adminToEdit);

                        // displaying new admin values
                        Console.Clear();
                        Console.WriteLine("Admin edited succesfull!");
                        Console.WriteLine("here's the new info:");
                        Console.WriteLine("name: " + adminToEdit._Name);
                        Console.WriteLine("Email: " + adminToEdit._Email);
                        Console.WriteLine("Phone Number: " + adminToEdit._PhoneNumber);
                        Console.WriteLine("Age: " + adminToEdit._Age);
                        Console.WriteLine("");

                        Console.WriteLine("Enter any key to continue");
                        Console.ReadKey(true);
                    }
            
                    
                    
                    
                    // Delete Admin
                    if (optionInput == '3')
                    {
                        List<Admin> AllAdmins = adminService.LoadAllAdmins();

                        while (true)
                        {

                            Console.WriteLine("What show do you want to delete?");
                            Console.WriteLine("");

                            // foreach loop that lists all news with id
                            foreach (Admin admin in AllAdmins)
                            {
                                Console.WriteLine("admin id: " + admin._Id);
                            }

                            string adminInput = Console.ReadLine();

                            if (adminInput == "b" || adminInput == "B")
                            {
                                break;
                            }

                            Admin adminFound = null;

                            // foreach loop that checks all shows if their id matches user's "adminInput"
                            // if there's a match, we put the show into "adminFound" to use for an if else statement afterwards
                            foreach (Admin admin in AllAdmins)
                            {
                                if (admin._Id.ToString() == adminInput)
                                {
                                    adminFound = admin;
                                }
                            }

                            if (adminFound != null)
                            {
                                Console.WriteLine("Succesfully Deleted admin: " + adminFound._Id);
                                adminService.DeleteAdmin(adminFound._Id);
                                Console.WriteLine("");
                                Console.WriteLine("enter any key to continue");
                                Console.ReadKey(true);
                                break;
                            }
                            else
                            {
                                Console.WriteLine("no admin found!");
                                Console.WriteLine("");
                                Console.WriteLine("enter any key to continue");
                                Console.ReadKey(true);
                                break;
                            }
                        }
                    }
            
                    
                    
                    
                    // Get all admins
                    if (optionInput == '4')
                    {
                        List<Admin> AllAdmins = adminService.LoadAllAdmins();

                        foreach (Admin admin in AllAdmins)
                        {
                            Console.WriteLine("Admin id: " + admin._Id);
                            Console.WriteLine("Name: " + admin._Name);
                            Console.WriteLine("Age: " + admin._Age);
                            Console.WriteLine("Email: " + admin._Email);
                            Console.WriteLine("Phone Number: " + admin._PhoneNumber);
                            Console.WriteLine("");
                        }
                
                        Console.WriteLine("Enter any key to go back to menu");
                        Console.ReadKey(true);
                    }
            
                    
                    
                    
                    // Create Artist
                    if (optionInput == '5')
                    {
                        Artist newArtist = new Artist();
                        
                        Console.WriteLine("What is their name?");
                        newArtist._Name = Console.ReadLine();
                        
                        // loops untill you write a number
                        Console.WriteLine("Input Age");
                        while (true)
                        {
                            string ageInput = Console.ReadLine();
                            if (int.TryParse(ageInput, out int age))
                            {
                                newArtist._Age = age;
                                break;
                            }
                            Console.WriteLine("Invalid age, please enter a number!");
                        }
                        
                        Console.WriteLine("What is their Email?");
                        newArtist._Email = Console.ReadLine();
                        
                        Console.WriteLine("What is their Phone Number");
                        newArtist._PhoneNumber = Console.ReadLine();
                        
                        Console.WriteLine("What are their skills");
                        newArtist._Skill = Console.ReadLine();

                        artistService.AddArtist(newArtist);
                
                        Console.Clear();
                
                        Console.WriteLine("Here's the new Admin info:");
                        Console.WriteLine("");
                        Console.WriteLine("name: " + newArtist._Name);
                        Console.WriteLine("");
                        Console.WriteLine("Email: " + newArtist._Email);
                        Console.WriteLine("");
                        Console.WriteLine("Phone Number: " + newArtist._PhoneNumber);
                        Console.WriteLine("");
                        Console.WriteLine("Age: " + newArtist._Age);
                        Console.WriteLine("");
                        Console.WriteLine("Enter any button to go back to news menu");
                        Console.ReadKey(true);
                    }
            
                    
                    
                    
                    // Edit Artist
                    if (optionInput == '6')
                    {
                        Console.WriteLine("What artist do you want to edit");
                        
                        // putting all artists into AllArtists
                        List<Artist> AllArtists = artistService.LoadAllArtists();

                        // Listing all artists in console with foreach loop
                        foreach (Artist artist in AllArtists)
                        {
                            Console.WriteLine(artist._Id + " - " + artist._Name);
                        }

                        // creating properties to use for foreach loop later
                        string artistInput = Console.ReadLine();
                        Artist artistToEdit = new Artist();
                        
                        // this loop goes through all artists and checks if the inputted artist id
                        // matches any of the artist id's in AllArtists list
                        // if they match, we put in that artist into "artistToEdit"
                        while (true)
                        {
                            foreach (Artist artist in AllArtists)
                            {
                                if (artistInput == artist._Id.ToString())
                                {
                                    artistToEdit = artist;
                                }
                            }
                            
                            break;
                        }
                        
                        // displaying current artist info
                        Console.WriteLine("Current info:");
                        Console.WriteLine("name: " + artistToEdit._Name);
                        Console.WriteLine("Email: " + artistToEdit._Email);
                        Console.WriteLine("Phone Number: " + artistToEdit._PhoneNumber);
                        Console.WriteLine("Age: " + artistToEdit._Age);
                        Console.WriteLine("Skills: " + artistToEdit._Skill);
                        Console.WriteLine("");
                        
                        // input section
                        Console.WriteLine("Input name");
                        artistToEdit._Name = Console.ReadLine();
                        
                        Console.WriteLine("Input Email");
                        artistToEdit._Email = Console.ReadLine();
                        
                        Console.WriteLine("Input Phone Number");
                        artistToEdit._PhoneNumber = Console.ReadLine();
                        
                        // loops untill you write a number
                        Console.WriteLine("Input Age");
                        while (true)
                        {
                            string ageInput = Console.ReadLine();
                            if (int.TryParse(ageInput, out int age))
                            {
                                artistToEdit._Age = age;
                                break;
                            }
                            Console.WriteLine("Invalid age, please enter a number!");
                        }
                        
                        Console.WriteLine("Input Skills");
                        artistToEdit._Skill = Console.ReadLine();
                        
                        // calling service to editartist with new values
                        artistService.EditArtist(artistToEdit);

                        // displaying new artist values
                        Console.Clear();
                        Console.WriteLine("Artist edited succesfull!");
                        Console.WriteLine("here's the new info:");
                        Console.WriteLine("name: " + artistToEdit._Name);
                        Console.WriteLine("Email: " + artistToEdit._Email);
                        Console.WriteLine("Phone Number: " + artistToEdit._PhoneNumber);
                        Console.WriteLine("Age: " + artistToEdit._Age);
                        Console.WriteLine("Skills: " + artistToEdit._Skill);
                        Console.WriteLine("");

                        Console.WriteLine("Enter any key to continue");
                        Console.ReadKey(true);
                    }
            
                    
                    
                    
                    // Delete Artist
                    if (optionInput == '7')
                    { 
                        List<Artist> allArtists = artistService.LoadAllArtists();

                        while (true)
                        {

                            Console.WriteLine("What artist do you want to delete?");
                            Console.WriteLine("");
                            
                            // foreach loop that lists all news with id
                            foreach (Artist artist in allArtists)
                            {
                                Console.WriteLine("artist id: " + artist._Id);
                            }

                            string artistInput = Console.ReadLine();

                            if (artistInput == "b" || artistInput == "B")
                            {
                                break;
                            }

                            Artist artistFound = null;

                            // foreach loop that checks all shows if their id matches user's "artistInput"
                            // if there's a match, we put the show into "artistFound" to use for an if else statement afterwards
                            foreach (Artist artist in allArtists)
                            {
                                if (artist._Id.ToString() == artistInput)
                                {
                                    artistFound = artist;
                                }
                            }

                            if (artistFound != null)
                            {
                                Console.WriteLine("Succesfully Deleted artist id: " + artistFound._Id);
                                artistService.DeleteArtist(artistFound._Id);
                                Console.WriteLine("");
                                Console.WriteLine("enter any key to continue");
                                Console.ReadKey(true);
                                break;
                            }
                            else
                            {
                                Console.WriteLine("no artist found!");
                                Console.WriteLine("");
                                Console.WriteLine("enter any key to continue");
                                Console.ReadKey(true);
                                break;
                            }
                        }
                    }
            
                    
                    
                    
                    // Get all artists
                    if (optionInput == '8')
                    {
                        List<Artist> AllArtists = artistService.LoadAllArtists();

                        foreach (Artist artist in AllArtists)
                        {
                            Console.WriteLine("Artist id: " + artist._Id);
                            Console.WriteLine("Name: " + artist._Name);
                            Console.WriteLine("Age: " + artist._Age);
                            Console.WriteLine("Email: " + artist._Email);
                            Console.WriteLine("Phone Number: " + artist._PhoneNumber);
                            Console.WriteLine("Skills: " + artist._Skill);
                            Console.WriteLine("");
                    
                        }
                
                        Console.WriteLine("Enter any key to go back to menu");
                        Console.ReadKey(true);
                    }
            
                    
                    
                    
                    // go back to main menu
                    if (optionInput == '9')
                    {
                        break;
                    }
            
                    // exception
                    else
                    {
                        Console.WriteLine("Invalid input");
                    }
                }
            }
            
            // Start Razorpages
            else if (input == '4')
            {
                Console.Clear();
                break;
            }
            else
            { 
                Console.WriteLine("Invalid input"); 
            } 
        }
    }
}