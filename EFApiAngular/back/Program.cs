using HelloWorldApi;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
// 1. Add CORS services
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200") // Angular's default port
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
})
    .AddDbContext<MyDatabase>();

builder.Services.AddControllers();
var app = builder.Build();

// 2. Use CORS middleware before authorization/controllers
app.UseCors("AllowAngular");

app.UseAuthorization();
app.MapControllers();
app.Run();