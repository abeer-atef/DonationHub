using Application;
using Infrastructure;
using Infrastructure.Identity;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var seeder = scope.ServiceProvider.GetRequiredService<IdentitySeeder>();
    await seeder.SeedAsync(app.Environment.IsDevelopment());
}
app.MapGet("/", () => "Hello World!");

app.Run();
