using Microsoft.EntityFrameworkCore;
using ServiceMonitoringAPI.Data;

var builder = WebApplication.CreateBuilder(args);

// Lägg till SQLite och databaskontext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=services.db"));

// Lägg till HttpClient för att kunna skicka HTTP-förfrågningar
builder.Services.AddHttpClient();

// Aktivera controllers och Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Skapa databasen vid första körningen
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.EnsureCreated();
}

// Aktivera Swagger UI
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
