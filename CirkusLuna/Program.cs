using CirkusLunaLibrary.Service;
using CirkusLunaLibrary.Repository;
using CirkusLunaLibrary.RepositoryInterface;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.Services.AddRazorPages();


// Register repositories
builder.Services.AddScoped<IAdminRepository, AdminRepository>();
builder.Services.AddScoped<IArtistRepository, ArtistRepository>();
builder.Services.AddScoped<IShowRepository, ShowRepository>();
builder.Services.AddScoped<INewsRepository, NewsRepository>();
builder.Services.AddScoped<IBookingRepository, BookingRepository>();



// Register services
builder.Services.AddScoped<AdminService>();
builder.Services.AddScoped<ArtistService>();
builder.Services.AddScoped<NewsService>();
builder.Services.AddScoped<ShowService>();
builder.Services.AddScoped<BookingService>();
builder.Services.AddScoped<TicketService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}


app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
    .WithStaticAssets();



// importing services
using var scope = app.Services.CreateScope();
var showService = scope.ServiceProvider.GetRequiredService<ShowService>();
var newsService = scope.ServiceProvider.GetRequiredService<NewsService>();
var adminService = scope.ServiceProvider.GetRequiredService<AdminService>();
var artistService = scope.ServiceProvider.GetRequiredService<ArtistService>();

ConsoleMenu.Run(showService, newsService, adminService, artistService);

app.Run();