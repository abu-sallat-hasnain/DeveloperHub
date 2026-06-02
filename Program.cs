using DeveloperHub.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// --- 1. YEH SERVICES ADD KAREIN ---
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor(); // <--- YEH ZAROORI HAI (Layout error ke liye)
builder.Services.AddSession();             // <--- Session ke liye

// Database Connection
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// --- 2. MIDDLEWARE YAHAN ADD KAREIN ---
app.UseSession(); // <--- Routing ke baad aur Authorization se pehle
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();