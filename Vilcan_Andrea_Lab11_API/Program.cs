using Microsoft.EntityFrameworkCore;
using Vilcan_Andrea_Lab11.Data;

var builder = WebApplication.CreateBuilder(args);

// services
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

var app = builder.Build();

// pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.MapControllers();
app.UseHttpsRedirection();

app.MapGet("/test", () => "API works!");

app.Run();