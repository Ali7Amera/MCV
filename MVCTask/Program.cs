using MVCTask.Repositories.Implementations;
using MVCTask.Repositories.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// ─── Services ───────────────────────────────────────────────
builder.Services.AddControllersWithViews();

// ✅ DIP (Dependency Inversion Principle)
// Controllers depend on abstractions (interfaces), not concrete classes.
// To swap In-Memory → EF Core, only change these 2 lines.
builder.Services.AddScoped<IProductRepository,      ProductRepository>();
builder.Services.AddScoped<INotificationRepository, NotificationRepository>();

// ────────────────────────────────────────────────────────────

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

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
