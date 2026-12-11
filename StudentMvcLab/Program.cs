using Microsoft.EntityFrameworkCore;
using StudentMvcLab.Data;

var builder = WebApplication.CreateBuilder(args);

// Add MVC controllers and views.
builder.Services.AddControllersWithViews();

// Register the database context and connect it to SQLite.
builder.Services.AddDbContext<SchoolDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

// The Students index page will be the default page.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Students}/{action=Index}/{id?}"
);

app.Run();