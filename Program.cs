var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Регистрация настроек электронной почты
builder.Services.Configure<NotifyWebApp.Models.EmailSettings>(
    builder.Configuration.GetSection("EmailSettings"));

// Регистрация сервиса отправки писем
builder.Services.AddScoped<NotifyWebApp.Services.EmailService>();

builder.Services.AddSingleton<NotifyWebApp.Services.NotificationLogService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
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
