using Microsoft.EntityFrameworkCore;
using Salat.Data;
using Salat.Models;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<SalatDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("Default") ??
                     "Server=(localdb)\\MSSQLLocalDB;Database=SalatDb;Trusted_Connection=True;"));
builder.Services.AddControllers();
builder.Services.AddControllers().AddJsonOptions(o =>
{
    o.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    o.JsonSerializerOptions.WriteIndented = true;
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ---- СИДИНГ ----
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<SalatDbContext>();
    db.Database.EnsureCreated();

    if (!db.FoodItems.Any())
    {
        db.FoodItems.AddRange(
            new FoodItem { Name = "Kartul", ProteinPct = 2.0, FatPct = 0.1, CarbsPct = 17.0 },
            new FoodItem { Name = "Hapukoor 20%", ProteinPct = 2.5, FatPct = 20.0, CarbsPct = 3.0 },
            new FoodItem { Name = "Vorst", ProteinPct = 12.0, FatPct = 25.0, CarbsPct = 1.5 }
        );
        db.SaveChanges();
    }
}
// -----------------

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();
app.Run();
