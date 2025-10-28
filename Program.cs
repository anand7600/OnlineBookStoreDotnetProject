using BookStoreApp.Services; // --- NEW ---

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddSession(); // enable Session

// --- NEW ---
// Register the BookService with DI
builder.Services.AddScoped<IBookService, BookService>();
// Register simple in-memory user service
builder.Services.AddSingleton<IUserService, UserService>();
// --- END NEW ---

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.UseSession();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
