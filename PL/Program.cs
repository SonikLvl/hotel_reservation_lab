using BLL.Interfaces; 
using BLL.Profiles; // Для AutoMapper
using BLL.Services;
using DAL.Data;
using DAL.Interfaces;
using DAL.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

var builder = WebApplication.CreateBuilder(args);

// Беремо рядок підключення з appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<HotelContext>(options =>
    options.UseNpgsql(connectionString));

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddAutoMapper(typeof(HotelProfile));

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<IRoomService, RoomService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IGuestService, GuestService>();

builder.Services.AddControllers();


var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    var context = services.GetRequiredService<HotelContext>();

    // Спробуємо підключитися 10 разів з паузою 2 секунди
    for (int i = 0; i < 10; i++)
    {
        try
        {
            logger.LogInformation($"Спроба підключення до БД #{i + 1}...");

            // Перевіряємо, чи можемо підключитися
            if (context.Database.CanConnect())
            {
                logger.LogInformation("Успішне підключення! Застосовуємо міграції...");
                context.Database.Migrate();
                logger.LogInformation("Міграції застосовано успішно.");
                break; // Виходимо з циклу, якщо все ок
            }
        }
        catch (Exception ex)
        {
            logger.LogWarning($"Помилка підключення: {ex.Message}");
            // Якщо це остання спроба - кидаємо помилку далі, щоб програма впала
            if (i == 9) throw;

            logger.LogInformation("Очікування 3 секунди перед наступною спробою...");
            System.Threading.Thread.Sleep(3000); // Чекаємо 3 секунди
        }
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
